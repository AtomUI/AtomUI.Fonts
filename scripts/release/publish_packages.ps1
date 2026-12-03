param(
    [Parameter(Mandatory)]
    [string] $PackageDirectory,
    [Parameter(Mandatory)]
    [ValidateSet('Shared', 'Family')]
    [string] $Kind
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($env:NUGET_API_KEY)) {
    throw 'NuGet Trusted Publishing did not provide a temporary API key.'
}

$plan = Get-Content (Join-Path $PackageDirectory 'publish-plan.json') -Raw | ConvertFrom-Json
$publishShared = $Kind -eq 'Shared'
$selected = $plan.publishPackages | Where-Object { ($_ -eq 'AtomUI.Fonts.Shared') -eq $publishShared }
foreach ($id in $selected) {
    $entry = $plan.packages | Where-Object { $_.id -eq $id }
    $version = $entry.targetVersion
    $package = Join-Path $PackageDirectory "$id.$version.nupkg"
    dotnet nuget push $package --api-key $env:NUGET_API_KEY --source https://api.nuget.org/v3/index.json
    if ($LASTEXITCODE -ne 0) {
        "FAILED OR AMBIGUOUS: $id $version. Inspect this run before a separately authorized retry." >> $env:GITHUB_STEP_SUMMARY
        throw 'Upload failed or was ambiguous.'
    }
    "ACCEPTED BY NUGET: $id $version" >> $env:GITHUB_STEP_SUMMARY
}
