#!/usr/bin/env bash
# AWS Resource Cleanup Automation
# Default mode is DRY RUN. Destructive actions require --execute
# Requires Bash 4+, AWS CLI v2, and jq.

set -uo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPORT_DIR="${SCRIPT_DIR}/reports"
mkdir -p "$REPORT_DIR"

TIMESTAMP="$(date +%Y%m%d_%H%M%S)"
REPORT_FILE="${REPORT_DIR}/cleanup_${TIMESTAMP}.log"

PROFILE="default"
EXPECTED_ACCOUNT=""
EXECUTE=false
DELETE_SNAPSHOTS=false

log() {
    local message="$1"
    printf '[%s] %s\n' "$(date '+%Y-%m-%d %H:%M:%S')" "$message" |
        tee -a "$REPORT_FILE"
}

run_delete() {
    local description="$1"
    shift

    if [[ "$EXECUTE" == true ]]; then
        log "DELETING: $description"
        if "$@" >>"$REPORT_FILE" 2>&1; then
            log "SUCCESS: $description"
        else
            log "FAILED: $description"
            return 1
        fi
    else
        log "DRY-RUN: $description"
        printf '  Command:'
        printf ' %q' "$@"
        printf '\n'
    fi
}

usage() {
    cat <<'EOF'
Usage:
  ./cleanup-aws.sh --account ACCOUNT_ID [options]

Options:
  --account ID          Expected 12-digit AWS account ID (required)
  --profile NAME        AWS CLI profile (default: default)
  --execute             Perform actual deletions (otherwise dry-run)
  --delete-snapshots    Also delete eligible self-owned EBS snapshots
  --help                Display this help

This script does NOT delete every AWS resource. RDS and S3 are inventory-only.
Review the source and dry-run report before any destructive execution.
EOF
}

while [[ $# -gt 0 ]]; do
    case "$1" in
        --account)
            [[ $# -ge 2 ]] || { echo "Missing account ID"; exit 1; }
            EXPECTED_ACCOUNT="$2"; shift 2 ;;
        --profile)
            [[ $# -ge 2 ]] || { echo "Missing profile"; exit 1; }
            PROFILE="$2"; shift 2 ;;
        --execute) EXECUTE=true; shift ;;
        --delete-snapshots) DELETE_SNAPSHOTS=true; shift ;;
        --help) usage; exit 0 ;;
        *) echo "Unknown argument: $1"; usage; exit 1 ;;
    esac
done

if [[ ! "$EXPECTED_ACCOUNT" =~ ^[0-9]{12}$ ]]; then
    echo "ERROR: Supply a valid 12-digit --account ID."
    exit 1
fi

for command in aws jq; do
    command -v "$command" >/dev/null 2>&1 || {
        echo "ERROR: $command is not installed."
        exit 1
    }
done

IDENTITY="$(aws sts get-caller-identity --profile "$PROFILE" --output json 2>/dev/null)" || {
    echo "ERROR: AWS authentication failed for profile '$PROFILE'."
    exit 1
}
ACCOUNT_ID="$(jq -r '.Account' <<<"$IDENTITY")"
CALLER_ARN="$(jq -r '.Arn' <<<"$IDENTITY")"

if [[ "$ACCOUNT_ID" != "$EXPECTED_ACCOUNT" ]]; then
    echo "ERROR: Account ID mismatch. Expected $EXPECTED_ACCOUNT; got $ACCOUNT_ID."
    exit 1
fi

log "Validated AWS account: $ACCOUNT_ID"
log "Caller: $CALLER_ARN"
log "Profile: $PROFILE"
log "Mode: $([[ "$EXECUTE" == true ]] && echo EXECUTE || echo DRY-RUN)"

if [[ "$EXECUTE" == true ]]; then
    echo
    echo "DESTRUCTIVE OPERATION: resources in account $ACCOUNT_ID may be deleted."
    read -r -p "Type DELETE-$ACCOUNT_ID to continue: " CONFIRM
    [[ "$CONFIRM" == "DELETE-$ACCOUNT_ID" ]] || {
        echo "Confirmation did not match. Exiting."
        exit 1
    }
fi

REGIONS_JSON="$(aws ec2 describe-regions --all-regions \
    --profile "$PROFILE" --output json)" || {
    log "ERROR: Unable to discover regions."
    exit 1
}
mapfile -t REGIONS < <(
    jq -r '.Regions[]
      | select(.OptInStatus == "opt-in-not-required" or .OptInStatus == "opted-in")
      | .RegionName' <<<"$REGIONS_JSON"
)
((${#REGIONS[@]} > 0)) || { log "No enabled regions found."; exit 1; }

is_protected() {
    # Input: JSON array of AWS tags.
    jq -e 'any(.[]?; .Key == "Keep" and ((.Value // "") | ascii_downcase) == "true")' \
        >/dev/null <<<"$1"
}

cleanup_ec2() {
    local region="$1" data item id tags
    log "Checking EC2 instances in $region"
    data="$(aws ec2 describe-instances --region "$region" --profile "$PROFILE" \
        --filters "Name=instance-state-name,Values=pending,running,stopping,stopped" \
        --output json)" || { log "FAILED to list EC2 instances in $region"; return; }

    while IFS= read -r item; do
        id="$(jq -r '.InstanceId' <<<"$item")"
        tags="$(jq -c '.Tags // []' <<<"$item")"
        if is_protected "$tags"; then
            log "SKIPPED protected EC2 instance $id"
            continue
        fi
        run_delete "EC2 instance $id in $region" aws ec2 terminate-instances \
            --instance-ids "$id" --region "$region" --profile "$PROFILE" || true
    done < <(jq -c '.Reservations[].Instances[]' <<<"$data")
}

cleanup_nat_gateways() {
    local region="$1" data item id tags
    log "Checking NAT Gateways in $region"
    data="$(aws ec2 describe-nat-gateways --region "$region" --profile "$PROFILE" \
        --filter "Name=state,Values=pending,available" --output json)" || {
        log "FAILED to list NAT Gateways in $region"; return;
    }

    while IFS= read -r item; do
        id="$(jq -r '.NatGatewayId' <<<"$item")"
        tags="$(jq -c '.Tags // []' <<<"$item")"
        if is_protected "$tags"; then
            log "SKIPPED protected NAT Gateway $id"
            continue
        fi
        if [[ "$EXECUTE" == true ]]; then
            if run_delete "NAT Gateway $id" aws ec2 delete-nat-gateway \
                --nat-gateway-id "$id" --region "$region" --profile "$PROFILE"; then
                log "Waiting for NAT Gateway $id to be deleted"
                aws ec2 wait nat-gateway-deleted --nat-gateway-ids "$id" \
                    --region "$region" --profile "$PROFILE" >>"$REPORT_FILE" 2>&1 ||
                    log "WARNING: waiter did not confirm deletion of $id"
            fi
        else
            log "DRY-RUN: Delete NAT Gateway $id"
        fi
    done < <(jq -c '.NatGateways[]' <<<"$data")
}

cleanup_elbv2() {
    local region="$1" data item arn name tag_response tags
    log "Checking Application/Network/Gateway Load Balancers in $region"
    data="$(aws elbv2 describe-load-balancers --region "$region" \
        --profile "$PROFILE" --output json)" || {
        log "FAILED to list ELBv2 load balancers in $region"; return;
    }

    while IFS= read -r item; do
        arn="$(jq -r '.LoadBalancerArn' <<<"$item")"
        name="$(jq -r '.LoadBalancerName' <<<"$item")"
        tag_response="$(aws elbv2 describe-tags --resource-arns "$arn" \
            --region "$region" --profile "$PROFILE" --output json 2>/dev/null)" || {
            log "SKIPPED $name: unable to verify resource tags"; continue;
        }
        tags="$(jq -c '.TagDescriptions[0].Tags // []' <<<"$tag_response")"
        if is_protected "$tags"; then
            log "SKIPPED protected Load Balancer $name"
            continue
        fi
        run_delete "Load Balancer $name" aws elbv2 delete-load-balancer \
            --load-balancer-arn "$arn" --region "$region" --profile "$PROFILE" || true
    done < <(jq -c '.LoadBalancers[]' <<<"$data")
}

cleanup_classic_elb() {
    local region="$1" data item name tag_response tags
    log "Checking Classic Load Balancers in $region"
    data="$(aws elb describe-load-balancers --region "$region" \
        --profile "$PROFILE" --output json)" || {
        log "FAILED to list Classic Load Balancers in $region"; return;
    }

    while IFS= read -r item; do
        name="$(jq -r '.LoadBalancerName' <<<"$item")"
        tag_response="$(aws elb describe-tags --load-balancer-names "$name" \
            --region "$region" --profile "$PROFILE" --output json 2>/dev/null)" || {
            log "SKIPPED $name: unable to verify resource tags"; continue;
        }
        tags="$(jq -c '.TagDescriptions[0].Tags // []' <<<"$tag_response")"
        if is_protected "$tags"; then
            log "SKIPPED protected Classic Load Balancer $name"
            continue
        fi
        run_delete "Classic Load Balancer $name" aws elb delete-load-balancer \
            --load-balancer-name "$name" --region "$region" --profile "$PROFILE" || true
    done < <(jq -c '.LoadBalancerDescriptions[]' <<<"$data")
}

cleanup_unattached_volumes() {
    local region="$1" data item id tags
    log "Checking unattached EBS volumes in $region"
    data="$(aws ec2 describe-volumes --region "$region" --profile "$PROFILE" \
        --filters "Name=status,Values=available" --output json)" || {
        log "FAILED to list EBS volumes in $region"; return;
    }

    while IFS= read -r item; do
        id="$(jq -r '.VolumeId' <<<"$item")"
        tags="$(jq -c '.Tags // []' <<<"$item")"
        if is_protected "$tags"; then
            log "SKIPPED protected EBS volume $id"
            continue
        fi
        run_delete "Unattached EBS volume $id" aws ec2 delete-volume \
            --volume-id "$id" --region "$region" --profile "$PROFILE" || true
    done < <(jq -c '.Volumes[]' <<<"$data")
}

cleanup_unassociated_eips() {
    local region="$1" data item allocation association tags
    log "Checking Elastic IP addresses in $region"
    data="$(aws ec2 describe-addresses --region "$region" \
        --profile "$PROFILE" --output json)" || {
        log "FAILED to list Elastic IP addresses in $region"; return;
    }

    while IFS= read -r item; do
        allocation="$(jq -r '.AllocationId // empty' <<<"$item")"
        association="$(jq -r '.AssociationId // empty' <<<"$item")"
        tags="$(jq -c '.Tags // []' <<<"$item")"
        [[ -n "$allocation" ]] || continue
        if [[ -n "$association" ]]; then
            log "SKIPPED associated Elastic IP $allocation"
            continue
        fi
        if is_protected "$tags"; then
            log "SKIPPED protected Elastic IP $allocation"
            continue
        fi
        run_delete "Unassociated Elastic IP $allocation" aws ec2 release-address \
            --allocation-id "$allocation" --region "$region" --profile "$PROFILE" || true
    done < <(jq -c '.Addresses[]' <<<"$data")
}

cleanup_snapshots() {
    local region="$1" data item id tags
    if [[ "$DELETE_SNAPSHOTS" != true ]]; then
        log "Skipping EBS snapshots in $region (use --delete-snapshots to opt in)"
        return
    fi
    log "Checking self-owned EBS snapshots in $region"
    data="$(aws ec2 describe-snapshots --owner-ids self --region "$region" \
        --profile "$PROFILE" --output json)" || {
        log "FAILED to list EBS snapshots in $region"; return;
    }

    while IFS= read -r item; do
        id="$(jq -r '.SnapshotId' <<<"$item")"
        tags="$(jq -c '.Tags // []' <<<"$item")"
        if is_protected "$tags"; then
            log "SKIPPED protected EBS snapshot $id"
            continue
        fi
        run_delete "Self-owned EBS snapshot $id" aws ec2 delete-snapshot \
            --snapshot-id "$id" --region "$region" --profile "$PROFILE" || true
    done < <(jq -c '.Snapshots[]' <<<"$data")
}

inventory_rds() {
    local region="$1" data
    log "Inventory-only: RDS databases in $region"
    data="$(aws rds describe-db-instances --region "$region" \
        --profile "$PROFILE" --output json)" || {
        log "FAILED to list RDS databases in $region"; return;
    }
    jq -r '.DBInstances[]? |
        "RDS: \(.DBInstanceIdentifier) | Status: \(.DBInstanceStatus)"' \
        <<<"$data" | tee -a "$REPORT_FILE"
}

log "Starting AWS cleanup inventory and selected cleanup operations"
log "Enabled regions discovered: ${#REGIONS[@]}"

for region in "${REGIONS[@]}"; do
    log "========== Region: $region =========="
    cleanup_ec2 "$region"
    cleanup_nat_gateways "$region"
    cleanup_elbv2 "$region"
    cleanup_classic_elb "$region"
    cleanup_unattached_volumes "$region"
    cleanup_unassociated_eips "$region"
    cleanup_snapshots "$region"
    inventory_rds "$region"
done

log "Inventory-only: S3 buckets (global)"
if S3_DATA="$(aws s3api list-buckets --profile "$PROFILE" --output json 2>/dev/null)"; then
    jq -r '.Buckets[]? | "S3 bucket: \(.Name)"' <<<"$S3_DATA" |
        tee -a "$REPORT_FILE"
else
    log "WARNING: Unable to list S3 buckets"
fi

log "Finished. Review report: $REPORT_FILE"
echo
echo "Finished. Report: $REPORT_FILE"
echo "Reminder: this script does not delete every AWS resource or guarantee a zero bill."
