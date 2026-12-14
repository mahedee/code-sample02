# AWS Cleanup Automation

A Bash/AWS CLI utility for inventorying and cleaning up a limited set of AWS resources.

## Important safety notice

This utility is destructive when run with `--execute`. It is **not** a complete AWS account cleanup tool and does **not** guarantee a zero AWS bill.

- Default behavior is dry-run.
- An expected 12-digit AWS account ID is mandatory.
- Destructive mode requires `--execute` and typing `DELETE-<account-id>`.
- Resources tagged `Keep=true` are skipped for resource types where tag checks are implemented.
- RDS databases and S3 buckets are inventory-only.
- EBS snapshot deletion is opt-in using `--delete-snapshots`.
- Review the script, IAM permissions, dependencies, and dry-run report before executing.
- Back up data and verify that the target account is disposable.
- Do not use this as-is against production or shared accounts.

## Supported operations

| Resource | Behavior |
|---|---|
| EC2 instances | Terminates pending/running/stopping/stopped instances |
| NAT Gateways | Deletes pending/available NAT Gateways and waits for deletion |
| ELBv2 | Deletes Application, Network, and Gateway Load Balancers |
| Classic ELB | Deletes Classic Load Balancers |
| EBS volumes | Deletes unattached (`available`) volumes |
| Elastic IPs | Releases unassociated Elastic IP allocations |
| EBS snapshots | Inventory by default; deletes self-owned snapshots only with opt-in |
| RDS | Inventory only |
| S3 | Bucket inventory only |

This script does not handle every AWS service, global resource, dependency, Marketplace subscription, support charge, data transfer charge, or retained backup.

## Prerequisites

- Bash 4+
- AWS CLI v2
- `jq`
- An AWS profile with permissions to describe resources and perform the selected delete operations

Prefer AWS IAM Identity Center or assumed roles over long-lived access keys. Use least-privilege permissions.

## Configure authentication

For a standard profile:

```bash
aws configure --profile dev
```

For IAM Identity Center:

```bash
aws configure sso --profile dev
aws sso login --profile dev
```

Check the identity:

```bash
aws sts get-caller-identity --profile dev
```

## Run a dry-run first

Replace the account ID with your actual 12-digit AWS account ID:

```bash
./cleanup-aws.sh --account 123456789012 --profile dev
```

The default mode does not perform deletions. Inspect the generated log under `reports/`.

## Execute selected cleanup operations

Only after reviewing the dry-run output and backing up anything important:

```bash
./cleanup-aws.sh --account 123456789012 --profile dev --execute
```

The script asks you to type:

```text
DELETE-123456789012
```

To additionally delete self-owned EBS snapshots:

```bash
./cleanup-aws.sh \
  --account 123456789012 \
  --profile dev \
  --execute \
  --delete-snapshots
```

Snapshot deletion can permanently remove backups. Review snapshots and retention requirements first.

## Protect resources

Tag supported resources with:

```text
Key=Keep
Value=true
```

Example for an EC2 instance:

```bash
aws ec2 create-tags \
  --resources i-0123456789abcdef0 \
  --tags Key=Keep,Value=true \
  --region us-east-1 \
  --profile dev
```

The script checks tags for the resource types where tag retrieval is implemented. Do not assume that every resource type is protected by this tag.

## Reports

Each run creates a timestamped log in `reports/`.

## Important implementation notes

- EC2 termination may delete attached EBS volumes according to each volume's `DeleteOnTermination` setting.
- NAT Gateway deletion is asynchronous.
- Some resources may fail deletion because of dependencies, service protection, or insufficient permissions.
- The script does not delete RDS databases, S3 buckets/objects, EKS clusters, ECS resources, Lambda functions, CloudWatch logs, ECR images, Route 53 zones, CloudFront distributions, AWS Backup recovery points, or many other billable resources.
- Use Terraform, CloudFormation, eksctl, Helm, or the relevant owning tool to remove infrastructure managed by those tools.
- Check all enabled regions and global services separately.
- Billing data can lag. Review AWS Billing and Cost Explorer after cleanup; deletion does not erase charges already incurred.

## License

Choose and add a license before publishing this repository.
