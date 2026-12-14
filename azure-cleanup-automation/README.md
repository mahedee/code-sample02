# Azure Cleanup Automation

A PowerShell script that deletes Azure resource groups in a disposable subscription to help stop unnecessary cloud bills.

## Important safety notice

This script is destructive when run with `-Execute`. Deleting a resource group permanently deletes **every resource and all data inside it**. It does **not** guarantee a zero Azure bill.

- Default behavior is dry-run. Nothing is deleted unless you pass `-Execute`.
- The target subscription ID is mandatory and is verified against the active Azure CLI context.
- Destructive mode requires typing `DELETE-<subscription-id>` (case-sensitive).
- The cleanup unit is the **resource group**. Individual resources are not deleted on their own.
- Resource groups are skipped when they:
  - have the tag `Keep=true`,
  - are listed in `config/exclude-resource-groups.txt`,
  - have any management lock, or
  - have locks that cannot be verified (fails closed).
- A group is retained if its resource inventory cannot be read.
- Review the dry-run report before executing, and back up anything important.
- Do not use this as-is against production or shared subscriptions.

## How it works

1. Verifies that Azure CLI is installed and that the requested subscription exists and is `Enabled`.
2. Selects the subscription with `az account set`.
3. In `-Execute` mode, asks you to type `DELETE-<subscription-id>`.
4. Lists all resource groups and the resources inside each one.
5. Skips protected, excluded, and locked groups.
6. Dry-run: logs which groups would be deleted. Execute: runs `az group delete --yes` for each remaining group.
7. Writes a log and two CSV reports to `reports/`.

## Prerequisites

- PowerShell 5.1 or PowerShell 7+
- [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) (`az`)
- An account with permission to read resource groups, resources, and locks, and to delete resource groups (for example, `Owner` or `Contributor` on the subscription)

## Sign in

```powershell
az login
az account list --output table
```

To confirm the active identity and subscription:

```powershell
az account show --output table
```

## Run a dry-run first

Replace the value with your own subscription ID (a 36-character GUID):

```powershell
.\cleanup-azure.ps1 -SubscriptionId "00000000-0000-0000-0000-000000000000"
```

The default mode does not delete anything. Inspect the log and CSV files under `reports/`.

## Execute the cleanup

Only after reviewing the dry-run output and backing up anything important:

```powershell
.\cleanup-azure.ps1 -SubscriptionId "00000000-0000-0000-0000-000000000000" -Execute
```

The script asks you to type:

```text
DELETE-00000000-0000-0000-0000-000000000000
```

Any other input cancels the run.

### Parameters

| Parameter | Required | Description |
|---|---|---|
| `-SubscriptionId` | Yes | Target subscription ID (GUID). Must match the subscription returned by Azure CLI. |
| `-Execute` | No | Enables deletion. Without it the script only reports what it would do. |
| `-ExcludeFile` | No | Path to the exclusion list. Defaults to `config\exclude-resource-groups.txt`. |

## Protect resource groups

There are three ways to keep a resource group.

**1. Exclusion file.** Add the group name, one per line, to `config/exclude-resource-groups.txt`. Blank lines and lines starting with `#` are ignored. Matching is case-insensitive.

```text
# Resource groups that must never be deleted.

rg-production
rg-shared-network
rg-security
rg-backup
```

Replace these sample entries with your own group names before running.

**2. Tag.** Tag the resource group with `Keep=true`:

```powershell
az group update --name rg-example --set tags.Keep=true
```

The tag is checked on the **resource group only**, not on individual resources inside it.

**3. Lock.** Any lock on the group causes it to be skipped:

```powershell
az lock create --name keep --lock-type CanNotDelete --resource-group rg-example
```

## Reports

Each run creates timestamped files in `reports/`:

| File | Contents |
|---|---|
| `cleanup_<timestamp>.log` | Full run log with levels (`INFO`, `WARN`, `ERROR`) |
| `inventory_<timestamp>.csv` | Every resource found: group, name, type, location, resource ID |
| `groups_<timestamp>.csv` | Per-group summary: location, resource count, protected, has locks, tags |

## Limitations

- Only resource groups are handled. Subscription-level items are not removed, such as role assignments, policy assignments, Microsoft Entra objects, and Marketplace subscriptions.
- `az group delete` waits for completion, so large groups can take a long time. Some deletions fail because of dependencies, service protection, or insufficient permissions; failures are logged and the script continues.
- Soft-deleted and retained data may continue to exist or incur cost after the group is deleted, for example soft-deleted Key Vaults and Cognitive Services accounts, and Recovery Services vault backups.
- Platform-managed groups (for example `NetworkWatcherRG` or AKS `MC_*` groups) are treated like any other group unless you exclude them.
- Resources managed by Terraform, Bicep, or similar tools should be removed through that tooling so state stays consistent.
- Billing data can lag. Review Azure Cost Management after cleanup; deletion does not erase charges already incurred.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.
