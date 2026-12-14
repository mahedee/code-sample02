
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[0-9a-fA-F-]{36}$')]
    [string]$SubscriptionId,

    [switch]$Execute,

    [string]$ExcludeFile = (
        Join-Path $PSScriptRoot "config\exclude-resource-groups.txt"
    )
)

$ErrorActionPreference = "Stop"

# ==========================================================
# Azure Resource Cleanup Automation
# Default mode: DRY RUN
# Cleanup unit: Azure Resource Group
# ==========================================================

$ReportDir = Join-Path $PSScriptRoot "reports"

New-Item -ItemType Directory `
    -Path $ReportDir -Force | Out-Null

$Stamp = Get-Date -Format "yyyyMMdd_HHmmss"

$LogFile = Join-Path $ReportDir "cleanup_$Stamp.log"
$InventoryFile = Join-Path $ReportDir "inventory_$Stamp.csv"
$GroupsFile = Join-Path $ReportDir "groups_$Stamp.csv"

# ----------------------------------------------------------
# Logging
# ----------------------------------------------------------

function Write-Log {
    param(
        [string]$Message,
        [string]$Level = "INFO"
    )

    $line = "[{0}] [{1}] {2}" -f `
        (Get-Date -Format "yyyy-MM-dd HH:mm:ss"),
        $Level,
        $Message

    Write-Host $line
    Add-Content -Path $LogFile -Value $line
}

# ----------------------------------------------------------
# Execute Azure CLI and parse JSON
# ----------------------------------------------------------

function Invoke-AzJson {
    param(
        [string[]]$Arguments
    )

    $output = & az @Arguments 2>&1

    if ($LASTEXITCODE -ne 0) {
        throw "Azure CLI command failed: $($output -join ' ')"
    }

    $text = $output -join "`n"

    if ([string]::IsNullOrWhiteSpace($text)) {
        return $null
    }

    return ($text | ConvertFrom-Json)
}

# ----------------------------------------------------------
# Check resource group exclusions
# ----------------------------------------------------------

function Test-KeepGroup {
    param(
        $Group,
        [string[]]$ExcludedNames
    )

    # Check Keep=true on the RESOURCE GROUP itself.

    if (
        $Group.tags -and
        $null -ne $Group.tags.Keep -and
        "$($Group.tags.Keep)".ToLowerInvariant() -eq "true"
    ) {
        return $true
    }

    # Check exclusion configuration file.

    return ($ExcludedNames -contains $Group.name)
}

# ----------------------------------------------------------
# Check resource group locks
# Fail closed if lock discovery fails.
# ----------------------------------------------------------

function Test-GroupLocks {
    param(
        [string]$GroupName
    )

    try {
        $locks = Invoke-AzJson -Arguments @(
            "lock",
            "list",
            "--resource-group", $GroupName,
            "--subscription", $SubscriptionId,
            "--output", "json"
        )

        if ($null -ne $locks -and @($locks).Count -gt 0) {

            Write-Log `
                "Skipping $GroupName because locks were found." `
                "WARN"

            return $true
        }

        return $false
    }
    catch {

        Write-Log `
            "Unable to verify locks for $GroupName. Skipping deletion." `
            "WARN"

        return $true
    }
}

# ----------------------------------------------------------
# Validate Azure CLI
# ----------------------------------------------------------

if (-not (Get-Command az -ErrorAction SilentlyContinue)) {
    throw "Azure CLI is not installed or not available in PATH."
}

Write-Log "Azure cleanup started."

Write-Log "Mode: $(if ($Execute) {'EXECUTE'} else {'DRY-RUN'})"

Write-Log "Requested subscription: $SubscriptionId"

# ----------------------------------------------------------
# Validate subscription and authentication
# ----------------------------------------------------------

$account = Invoke-AzJson -Arguments @(
    "account",
    "show",
    "--subscription", $SubscriptionId,
    "--output", "json"
)

if ($account.id -ne $SubscriptionId) {
    throw "Azure subscription ID mismatch."
}

if ($account.state -ne "Enabled") {
    throw "Subscription is not enabled."
}

# Set the active subscription explicitly.

& az account set --subscription $SubscriptionId

if ($LASTEXITCODE -ne 0) {
    throw "Unable to select the target subscription."
}

Write-Log "Subscription: $($account.name)"
Write-Log "Subscription ID: $($account.id)"
Write-Log "Tenant: $($account.tenantId)"
Write-Log "Identity: $($account.user.name)"

# ----------------------------------------------------------
# Require explicit confirmation for destructive execution
# ----------------------------------------------------------

if ($Execute) {

    Write-Host ""
    Write-Host "WARNING: DESTRUCTIVE AZURE CLEANUP"
    Write-Host "Subscription: $SubscriptionId"
    Write-Host ""

    Write-Host "This operation can permanently delete resources"
    Write-Host "and data contained in eligible resource groups."

    Write-Host ""

    $confirmation = Read-Host `
        "Type DELETE-$SubscriptionId to continue"

    if ($confirmation -cne "DELETE-$SubscriptionId") {
        throw "Confirmation failed. Cleanup cancelled."
    }
}

# ----------------------------------------------------------
# Read exclusion file
# ----------------------------------------------------------

$excludedNames = @()

if (Test-Path -LiteralPath $ExcludeFile) {

    $excludedNames = @(
        Get-Content -LiteralPath $ExcludeFile |
        ForEach-Object { $_.Trim() } |
        Where-Object {
            $_ -and -not $_.StartsWith("#")
        }
    )
}

# ----------------------------------------------------------
# Discover resource groups
# ----------------------------------------------------------

$groups = Invoke-AzJson -Arguments @(
    "group",
    "list",
    "--subscription", $SubscriptionId,
    "--output", "json"
)

if ($null -eq $groups -or @($groups).Count -eq 0) {

    Write-Log "No resource groups found."
    exit 0
}

$inventory = [System.Collections.Generic.List[object]]::new()

$groupReport = [System.Collections.Generic.List[object]]::new()

# ----------------------------------------------------------
# Process resource groups
# ----------------------------------------------------------

foreach ($group in @($groups)) {

    $name = $group.name

    Write-Log "Inspecting resource group: $name"

    # Retrieve all resources in the group.

    try {

        $resources = Invoke-AzJson -Arguments @(
            "resource",
            "list",
            "--resource-group", $name,
            "--subscription", $SubscriptionId,
            "--output", "json"
        )

    }
    catch {

        Write-Log `
            "Inventory failed for $name. Retaining the group." `
            "ERROR"

        continue
    }

    # Build resource inventory.

    foreach ($resource in @($resources)) {

        $inventory.Add([PSCustomObject]@{

            SubscriptionId = $SubscriptionId

            ResourceGroup = $name

            ResourceName = $resource.name

            ResourceType = $resource.type

            Location = $resource.location

            ResourceId = $resource.id

        })
    }

    $keep = Test-KeepGroup `
        -Group $group `
        -ExcludedNames $excludedNames

    $locked = Test-GroupLocks -GroupName $name

    $resourceCount = @($resources).Count

    # Add resource group information to report.

    $groupReport.Add([PSCustomObject]@{

        ResourceGroup = $name

        Location = $group.location

        ResourceCount = $resourceCount

        Protected = $keep

        HasLocks = $locked

        Tags = (
            $group.tags |
            ConvertTo-Json -Compress -Depth 10
        )
    })

    # Skip protected groups.

    if ($keep) {

        Write-Log "RETAIN: $name is protected."

        continue
    }

    # Skip locked groups.

    if ($locked) {

        continue
    }

    # ------------------------------------------------------
    # DRY RUN
    # ------------------------------------------------------

    if (-not $Execute) {

        Write-Log `
            "DRY-RUN: Would delete $name containing $resourceCount resources."

        continue
    }

    # ------------------------------------------------------
    # DELETE RESOURCE GROUP
    # ------------------------------------------------------

    Write-Log "DELETE REQUEST: $name" "WARN"

    $deleteOutput = & az group delete `
        --name $name `
        --subscription $SubscriptionId `
        --yes 2>&1

    if ($LASTEXITCODE -eq 0) {

        Write-Log `
            "Delete command completed successfully for $name."

    }
    else {

        Write-Log `
            "Delete command failed for $name : $($deleteOutput -join ' ')" `
            "ERROR"
    }
}

# ----------------------------------------------------------
# Export resource inventory
# ----------------------------------------------------------

if ($inventory.Count -gt 0) {

    $inventory |
        Export-Csv `
            -Path $InventoryFile `
            -NoTypeInformation `
            -Encoding UTF8

    Write-Log "Inventory saved: $InventoryFile"
}

# ----------------------------------------------------------
# Export resource group report
# ----------------------------------------------------------

$groupReport |
    Export-Csv `
        -Path $GroupsFile `
        -NoTypeInformation `
        -Encoding UTF8

Write-Log "Group report saved: $GroupsFile"

# ----------------------------------------------------------
# Finish
# ----------------------------------------------------------

if ($Execute) {

    Write-Log "Cleanup execution finished."

    Write-Log `
        "Verify remaining resource groups and resources in Azure."

}
else {

    Write-Log "DRY-RUN ONLY. No resource groups were deleted."

}

Write-Host ""
Write-Host "Azure cleanup processing completed."
Write-Host "Reports: $ReportDir"
