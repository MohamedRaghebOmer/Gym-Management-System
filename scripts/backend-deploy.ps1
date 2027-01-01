<#
.SYNOPSIS
    Deploys the GYM Management System backend API to Azure Container Apps.

.DESCRIPTION
    Idempotently provisions/updates the Azure Resource Group, Azure Container Registry (ACR),
    Container Apps Environment (`gym-api-env-standard`), and Container App (`gym-api-standard`),
    builds and pushes the Docker image from backend/GYM.API/Dockerfile (unless -SkipBuild is passed),
    and applies all secrets and environment variables via Azure ARM REST API using a temporary JSON
    body file so Windows cmd.exe never parses or corrupts special characters such as `&`, `=`,
    `;`, or `?` in connection strings.

    Never prints secret values to console output.

.EXAMPLE
    .\scripts\backend-deploy.ps1
    .\scripts\backend-deploy.ps1 -SkipBuild -ImageTag 20261231131415
    .\scripts\backend-deploy.ps1 -BuildMode docker
#>

[CmdletBinding()]
param(
    [string]$EnvFile = (Join-Path (Split-Path -Parent $PSScriptRoot) "backend\deploy.local.env"),
    [string]$SubscriptionId = "21ac91ad-6f32-4b82-a96e-f2da13aef930",
    [string]$Account = "mohamed.ragheb.25411208@cs.epnu.edu.eg",
    [string]$ResourceGroup = "GymManagement-RG",
    [string]$Location = "austriaeast",
    [string[]]$FallbackLocations = @("austriaeast", "germanywestcentral", "belgiumcentral", "centralindia"),
    [string]$ContainerAppsEnv = "gym-api-env-standard",
    [string]$ContainerAppName = "gym-api-standard",
    [string]$AcrName = "gymacr",
    [string]$ImageName = "gym-api",
    [string]$ImageTag = (Get-Date -Format "yyyyMMddHHmmss"),
    [ValidateSet("auto", "acr", "docker")]
    [string]$BuildMode = "auto",
    [switch]$SkipBuild
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Write-Step {
    param([string]$Message)
    Write-Host "`n==> $Message" -ForegroundColor Cyan
}

function Normalize-RegionName {
    param([string]$Region)
    return ($Region -replace '\s+', '').ToLowerInvariant()
}

function Import-EnvFile {
    param([string]$Path)

    if (-not (Test-Path -LiteralPath $Path)) {
        throw "Environment file not found: '$Path'. Copy 'backend/deploy.local.env.example' to 'backend/deploy.local.env' and fill in your values."
    }

    $vars = @{}
    $malformedLines = @()
    $lineNumber = 0

    foreach ($rawLine in (Get-Content -LiteralPath $Path)) {
        $lineNumber++
        $line = $rawLine.Trim()

        if ([string]::IsNullOrWhiteSpace($line) -or $line.StartsWith("#")) {
            continue
        }

        if ($line -notmatch '^([A-Za-z_][A-Za-z0-9_]*)\s*=(.*)$') {
            # Do NOT echo the line content because it may be part of a wrapped secret.
            $malformedLines += $lineNumber
            continue
        }

        $key = $matches[1].Trim()
        $value = $matches[2].Trim()

        # Strip matching surrounding single or double quotes.
        if ($value.Length -ge 2) {
            if (($value.StartsWith('"') -and $value.EndsWith('"')) -or
                ($value.StartsWith("'") -and $value.EndsWith("'"))) {
                $value = $value.Substring(1, $value.Length - 2)
            }
        }

        $vars[$key] = $value
    }

    if ($malformedLines.Count -gt 0) {
        $linesText = $malformedLines -join ", "
        throw "Malformed line(s) in '$Path' at line number(s): $linesText. Ensure every entry uses KEY=VALUE on a single line (no accidental line breaks in base64 keys)."
    }

    return $vars
}

function Assert-Base64 {
    param(
        [string]$Key,
        [string]$Value
    )
    try {
        [void][Convert]::FromBase64String($Value)
    }
    catch {
        throw "Environment variable '$Key' is not valid single-line Base64."
    }
}

function Test-AzCommand {
    if (-not (Get-Command az -ErrorAction SilentlyContinue)) {
        throw "Azure CLI ('az') is not installed or not in PATH. Install it from https://aka.ms/installazurecliwindows"
    }
}

function Invoke-AzJson {
    param([string[]]$Arguments)
    $output = & az @Arguments --only-show-errors -o json
    if ($LASTEXITCODE -ne 0) {
        throw "Azure CLI command failed: az $($Arguments -join ' ')"
    }
    $text = ($output -join "`n").Trim()
    if ([string]::IsNullOrWhiteSpace($text)) {
        return $null
    }
    return $text | ConvertFrom-Json
}

function Get-DeterministicAcrName {
    param(
        [string]$BaseName,
        [string]$SubId
    )
    $cleanBase = ($BaseName.ToLowerInvariant() -replace '[^a-z0-9]', '')
    if ($cleanBase.Length -lt 5) {
        $cleanBase = "gymacr"
    }
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($SubId)
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        $hash = ($sha.ComputeHash($bytes) | ForEach-Object { $_.ToString("x2") }) -join ""
    }
    finally {
        $sha.Dispose()
    }
    $suffix = $hash.Substring(0, 6)
    $maxBaseLen = 50 - $suffix.Length
    if ($cleanBase.Length -gt $maxBaseLen) {
        $cleanBase = $cleanBase.Substring(0, $maxBaseLen)
    }
    return "$cleanBase$suffix"
}

function Select-SupportedLocation {
    param(
        [string]$SubId,
        [string]$Preferred,
        [string[]]$Fallbacks
    )

    $candidates = @($Preferred) + ($Fallbacks | Where-Object { $_ -ne $Preferred })

    # Check subscription allowed-locations policy (e.g., Azure for Students)
    $policyAllowed = @()
    $policyOutput = & az policy assignment list `
        --scope "/subscriptions/$SubId" `
        --query "[?displayName=='Allowed resource deployment regions'].parameters.listOfAllowedLocations.value[]" `
        -o tsv --only-show-errors 2>$null
    if ($LASTEXITCODE -eq 0 -and $policyOutput) {
        $policyAllowed = @($policyOutput | ForEach-Object { Normalize-RegionName $_ } | Where-Object { $_ })
    }

    $appProvider = Invoke-AzJson -Arguments @("provider", "show", "--namespace", "Microsoft.App")
    $acrProvider = Invoke-AzJson -Arguments @("provider", "show", "--namespace", "Microsoft.ContainerRegistry")

    $acaResource = $appProvider.resourceTypes | Where-Object { $_.resourceType -eq "managedEnvironments" }
    $acrResource = $acrProvider.resourceTypes | Where-Object { $_.resourceType -eq "registries" }

    $acaLocations = if ($acaResource -and $acaResource.locations) {
        @($acaResource.locations | ForEach-Object { Normalize-RegionName $_ })
    } else { @() }

    $acrLocations = if ($acrResource -and $acrResource.locations) {
        @($acrResource.locations | ForEach-Object { Normalize-RegionName $_ })
    } else { @() }

    foreach ($candidate in $candidates) {
        $norm = Normalize-RegionName $candidate
        $inPolicy = ($policyAllowed.Count -eq 0) -or ($policyAllowed -contains $norm)
        $inAca = ($acaLocations.Count -eq 0) -or ($acaLocations -contains $norm)
        $inAcr = ($acrLocations.Count -eq 0) -or ($acrLocations -contains $norm)

        if ($inPolicy -and $inAca -and $inAcr) {
            if ($candidate -ne $Preferred) {
                Write-Warning "Preferred region '$Preferred' is unavailable or disallowed by policy. Using '$candidate'."
            }
            return $candidate
        }
    }

    # Fall back to any intersection if provided candidates did not match
    if ($policyAllowed.Count -gt 0) {
        $common = @($policyAllowed | Where-Object { ($acaLocations -contains $_) -and ($acrLocations -contains $_) })
        if ($common.Count -gt 0) {
            Write-Warning "Candidate regions were disallowed. Using policy-allowed region '$($common[0])'."
            return $common[0]
        }
    }

    throw "No region supports both Azure Container Apps and ACR under subscription policy restrictions."
}

function Resolve-TargetPort {
    param([hashtable]$EnvVars)
    if ($EnvVars.ContainsKey("API__HTTP__PORT") -and -not [string]::IsNullOrWhiteSpace($EnvVars["API__HTTP__PORT"])) {
        $port = 0
        if (-not [int]::TryParse($EnvVars["API__HTTP__PORT"], [ref]$port) -or $port -lt 1 -or $port -gt 65535) {
            throw "API__HTTP__PORT must be a valid TCP port (1-65535)."
        }
        return $port
    }
    return 8080
}

function Test-DockerDaemon {
    if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
        return $false
    }
    $null = & docker info 2>$null
    return ($LASTEXITCODE -eq 0)
}

function Wait-ForContainerAppProvisioning {
    param(
        [string]$AppName,
        [string]$RgName,
        [int]$TimeoutSeconds = 300,
        [int]$PollSeconds = 10
    )

    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        $app = Invoke-AzJson -Arguments @("containerapp", "show", "--name", $AppName, "--resource-group", $RgName)
        $state = $app.properties.provisioningState
        $latestRev = $app.properties.latestRevisionName
        $deployErr = if ($app.properties.PSObject.Properties.Name -contains "deploymentErrors") { $app.properties.deploymentErrors } else { $null }

        Write-Host "  Provisioning state: $state (latest revision: $latestRev)"

        if ($state -eq "Succeeded") {
            return $app
        }
        if ($state -eq "Failed" -or $state -eq "Canceled") {
            throw "Container App '$AppName' provisioning failed ($state). Error: $deployErr"
        }

        Start-Sleep -Seconds $PollSeconds
    }

    throw "Timed out waiting for Container App '$AppName' provisioning to complete after ${TimeoutSeconds}s."
}

# ============================================================
# 1. Load & Validate deploy.local.env
# ============================================================
Write-Step "Loading and validating environment file"
$envVars = Import-EnvFile -Path $EnvFile

# Optional Azure overrides from env file
if ($envVars.ContainsKey("AZURE_SUBSCRIPTION_ID") -and $envVars["AZURE_SUBSCRIPTION_ID"]) {
    $SubscriptionId = $envVars["AZURE_SUBSCRIPTION_ID"]
}
if ($envVars.ContainsKey("AZURE_RESOURCE_GROUP") -and $envVars["AZURE_RESOURCE_GROUP"]) {
    $ResourceGroup = $envVars["AZURE_RESOURCE_GROUP"]
}
if ($envVars.ContainsKey("AZURE_LOCATION") -and $envVars["AZURE_LOCATION"]) {
    $Location = $envVars["AZURE_LOCATION"]
}
if ($envVars.ContainsKey("AZURE_CONTAINERAPPS_ENV") -and $envVars["AZURE_CONTAINERAPPS_ENV"]) {
    $ContainerAppsEnv = $envVars["AZURE_CONTAINERAPPS_ENV"]
}
if ($envVars.ContainsKey("AZURE_CONTAINER_APP_NAME") -and $envVars["AZURE_CONTAINER_APP_NAME"]) {
    $ContainerAppName = $envVars["AZURE_CONTAINER_APP_NAME"]
}
if ($envVars.ContainsKey("AZURE_ACR_NAME") -and $envVars["AZURE_ACR_NAME"]) {
    $AcrName = $envVars["AZURE_ACR_NAME"]
}

# Strict safeguard: never deploy to the preserved Express fallback resources.
if ($ContainerAppsEnv -ieq "gym-api-env" -or $ContainerAppName -ieq "gym-api") {
    throw "Refusing to deploy to preserved Express fallback resource (Environment='$ContainerAppsEnv', ContainerApp='$ContainerAppName'). Target 'gym-api-env-standard' / 'gym-api-standard' instead."
}
if ($ResourceGroup -ine "GymManagement-RG") {
    throw "Unexpected ResourceGroup '$ResourceGroup'. Expected 'GymManagement-RG'."
}
Write-Host "Target verified: RG='$ResourceGroup', Env='$ContainerAppsEnv', App='$ContainerAppName', ACR='$AcrName'." -ForegroundColor Green

$requiredKeys = @(
    "JWT__ISSUER",
    "JWT__AUDIENCE",
    "JWT__KEY_ID",
    "JWT__PRIVATE_KEY__BASE64",
    "JWT__PUBLIC__KEY__BASE64",
    "ConnectionStrings__DefaultConnection",
    "ConnectionStrings__Redis",
    "EMAIL__VERIFICATIONURL",
    "RESEND_API_KEY",
    "GOOGLE__CLIENTID",
    "GOOGLE__CLIENTSECRET"
)

$missingKeys = @()
foreach ($key in $requiredKeys) {
    if (-not $envVars.ContainsKey($key) -or [string]::IsNullOrWhiteSpace($envVars[$key])) {
        $missingKeys += $key
    }
    elseif ($envVars[$key] -like "REPLACE_WITH_*") {
        $missingKeys += "$key (still contains placeholder)"
    }
}

if ($missingKeys.Count -gt 0) {
    throw "Missing or placeholder required variable(s) in '$EnvFile':`n - $($missingKeys -join "`n - ")"
}

Assert-Base64 -Key "JWT__PRIVATE_KEY__BASE64" -Value $envVars["JWT__PRIVATE_KEY__BASE64"]
Assert-Base64 -Key "JWT__PUBLIC__KEY__BASE64" -Value $envVars["JWT__PUBLIC__KEY__BASE64"]

$aspNetEnv = "Production"
if ($envVars.ContainsKey("ASPNETCORE__ENVIRONMENT") -and -not [string]::IsNullOrWhiteSpace($envVars["ASPNETCORE__ENVIRONMENT"])) {
    $aspNetEnv = $envVars["ASPNETCORE__ENVIRONMENT"]
}
elseif ($envVars.ContainsKey("ASPNETCORE_ENVIRONMENT") -and -not [string]::IsNullOrWhiteSpace($envVars["ASPNETCORE_ENVIRONMENT"])) {
    $aspNetEnv = $envVars["ASPNETCORE_ENVIRONMENT"]
}

$targetPort = Resolve-TargetPort -EnvVars $envVars
$jwtAccessMinutes = if ($envVars.ContainsKey("JWT__ACCESS_TOKEN_MINUTES") -and $envVars["JWT__ACCESS_TOKEN_MINUTES"]) { $envVars["JWT__ACCESS_TOKEN_MINUTES"] } else { "5" }
$jwtRefreshDays = if ($envVars.ContainsKey("JWT__REFRESH_TOKEN_DAYS") -and $envVars["JWT__REFRESH_TOKEN_DAYS"]) { $envVars["JWT__REFRESH_TOKEN_DAYS"] } else { "30" }

Write-Host "Validated $($requiredKeys.Count) required variables. Target port: $targetPort, Environment: $aspNetEnv." -ForegroundColor Green

# ============================================================
# 2. Verify Azure CLI Login & Subscription
# ============================================================
Write-Step "Verifying Azure CLI authentication and subscription"
Test-AzCommand

$currentAccount = & az account show --only-show-errors -o json 2>$null
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace(($currentAccount -join ""))) {
    Write-Host "Not signed in to Azure. Launching interactive login for $Account..." -ForegroundColor Yellow
    & az login | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "Azure login failed."
    }
}

& az account set --subscription $SubscriptionId
if ($LASTEXITCODE -ne 0) {
    throw "Failed to select Azure subscription '$SubscriptionId'. Ensure you are signed in as '$Account'."
}

$activeSub = Invoke-AzJson -Arguments @("account", "show")
if ($activeSub.id -ne $SubscriptionId) {
    throw "Active subscription '$($activeSub.id)' does not match expected '$SubscriptionId'."
}
Write-Host "Using subscription: $($activeSub.name) ($($activeSub.id)) as $($activeSub.user.name)" -ForegroundColor Green

# ============================================================
# 3. Register Resource Providers & Ensure containerapp Extension
# ============================================================
Write-Step "Ensuring Azure resource providers and containerapp extension"
foreach ($ns in @("Microsoft.App", "Microsoft.OperationalInsights", "Microsoft.ContainerRegistry")) {
    $state = (& az provider show --namespace $ns --query "registrationState" -o tsv --only-show-errors 2>$null)
    if ($state -ne "Registered") {
        Write-Host "Registering provider $ns..."
        & az provider register --namespace $ns --wait | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to register resource provider '$ns'."
        }
    }
}

$null = & az extension show --name containerapp 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "Installing Azure CLI extension 'containerapp'..."
    & az extension add --name containerapp --upgrade | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to install 'containerapp' Azure CLI extension."
    }
}

# ============================================================
# 4. Select Region & Create Resource Group (Idempotent)
# ============================================================
Write-Step "Checking region availability and Resource Group '$ResourceGroup'"
$selectedLocation = Select-SupportedLocation -SubId $SubscriptionId -Preferred $Location -Fallbacks $FallbackLocations
Write-Host "Selected region for new resources: $selectedLocation" -ForegroundColor Green

$rgExists = (& az group exists --name $ResourceGroup -o tsv)
if ($rgExists -ne "true") {
    Write-Host "Creating Resource Group '$ResourceGroup' in '$selectedLocation'..."
    & az group create --name $ResourceGroup --location $selectedLocation -o none
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to create Resource Group '$ResourceGroup'."
    }
}
else {
    Write-Host "Resource Group '$ResourceGroup' already exists."
}

# ============================================================
# 5. Create or Reuse Azure Container Registry (Idempotent)
# ============================================================
Write-Step "Ensuring Azure Container Registry"
$acrExistsInRg = $false
$acrLocation = $selectedLocation
$existingAcr = & az acr show --name $AcrName --resource-group $ResourceGroup --only-show-errors -o json 2>$null
if ($LASTEXITCODE -eq 0 -and -not [string]::IsNullOrWhiteSpace(($existingAcr -join ""))) {
    $acrObj = ($existingAcr -join "`n") | ConvertFrom-Json
    $acrExistsInRg = $true
    $acrLocation = Normalize-RegionName $acrObj.location
    Write-Host "Reusing existing ACR '$AcrName' in '$ResourceGroup' ($acrLocation)."
}
else {
    $nameCheck = Invoke-AzJson -Arguments @("acr", "check-name", "--name", $AcrName)
    if (-not $nameCheck.nameAvailable) {
        $generatedAcr = Get-DeterministicAcrName -BaseName $AcrName -SubId $SubscriptionId
        Write-Warning "ACR name '$AcrName' is already taken globally ($($nameCheck.reason)). Checking '$generatedAcr'..."
        $existingGen = & az acr show --name $generatedAcr --resource-group $ResourceGroup --only-show-errors -o json 2>$null
        if ($LASTEXITCODE -eq 0 -and -not [string]::IsNullOrWhiteSpace(($existingGen -join ""))) {
            $acrObj = ($existingGen -join "`n") | ConvertFrom-Json
            $AcrName = $generatedAcr
            $acrExistsInRg = $true
            $acrLocation = Normalize-RegionName $acrObj.location
            Write-Host "Reusing existing ACR '$AcrName' in '$ResourceGroup' ($acrLocation)."
        }
        else {
            $genCheck = Invoke-AzJson -Arguments @("acr", "check-name", "--name", $generatedAcr)
            if (-not $genCheck.nameAvailable) {
                throw "Generated ACR name '$generatedAcr' is also unavailable. Re-run with -AcrName <unique-name>."
            }
            $AcrName = $generatedAcr
        }
    }
}

if (-not $acrExistsInRg) {
    Write-Host "Creating ACR '$AcrName' (SKU: Basic) in '$acrLocation'..."
    & az acr create `
        --resource-group $ResourceGroup `
        --name $AcrName `
        --location $acrLocation `
        --sku Basic `
        --admin-enabled true `
        -o none
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to create ACR '$AcrName'."
    }
}

$acrLoginServer = (& az acr show --name $AcrName --resource-group $ResourceGroup --query "loginServer" -o tsv)
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($acrLoginServer)) {
    throw "Could not retrieve ACR login server for '$AcrName'."
}
$acrCreds = Invoke-AzJson -Arguments @("acr", "credential", "show", "--name", $AcrName, "--resource-group", $ResourceGroup)
$acrUsername = $acrCreds.username
$acrPassword = $acrCreds.passwords[0].value

# ============================================================
# 6. Build and Push Docker Image (or Reuse with -SkipBuild)
# ============================================================
$repoRoot = Split-Path -Parent $PSScriptRoot
$backendDir = Join-Path $repoRoot "backend"
$fullImage = "${acrLoginServer}/${ImageName}:${ImageTag}"
$latestImage = "${acrLoginServer}/${ImageName}:latest"
$dockerfilePath = Join-Path $backendDir "GYM.API\Dockerfile"

if ($SkipBuild) {
    Write-Step "Skipping Docker build; verifying image exists in ACR: ${ImageName}:${ImageTag}"
    $tags = & az acr repository show-tags --name $AcrName --repository $ImageName -o tsv --only-show-errors
    if ($LASTEXITCODE -ne 0 -or -not ($tags -contains $ImageTag)) {
        throw "Image tag '$ImageTag' was not found in ACR repository '$AcrName/$ImageName'."
    }
    Write-Host "Confirmed existing image: $fullImage" -ForegroundColor Green
}
else {
    if (-not (Test-Path -LiteralPath $dockerfilePath)) {
        throw "Dockerfile not found at '$dockerfilePath'."
    }

    $effectiveBuildMode = $BuildMode
    if ($effectiveBuildMode -eq "auto") {
        if ($acrLocation -eq "austriaeast") {
            # ACR Tasks (az acr build) is not supported in austriaeast.
            if (-not (Test-DockerDaemon)) {
                throw "Local Docker daemon is required for building in region '$acrLocation' because ACR Tasks ('az acr build') is unsupported there."
            }
            $effectiveBuildMode = "docker"
        }
        else {
            $effectiveBuildMode = if (Test-DockerDaemon) { "docker" } else { "acr" }
        }
    }

    Write-Step "Building and pushing container image ($effectiveBuildMode mode): $fullImage"
    if ($effectiveBuildMode -eq "docker") {
        & az acr login --name $AcrName
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to log in to ACR '$AcrName' with Docker."
        }

        & docker build -f $dockerfilePath -t $fullImage -t $latestImage $backendDir
        if ($LASTEXITCODE -ne 0) {
            throw "Local Docker build failed."
        }

        & docker push $fullImage
        if ($LASTEXITCODE -ne 0) {
            throw "Docker push failed for '$fullImage'."
        }

        & docker push $latestImage
        if ($LASTEXITCODE -ne 0) {
            throw "Docker push failed for '$latestImage'."
        }
    }
    else {
        & az acr build `
            --registry $AcrName `
            --resource-group $ResourceGroup `
            --image "${ImageName}:${ImageTag}" `
            --image "${ImageName}:latest" `
            --file $dockerfilePath `
            $backendDir
        if ($LASTEXITCODE -ne 0) {
            throw "ACR remote build failed."
        }
    }
}

# ============================================================
# 7. Create or Reuse Container Apps Environment (Idempotent)
# ============================================================
Write-Step "Ensuring Container Apps Environment '$ContainerAppsEnv'"
$envLocation = $selectedLocation
$existingEnvRaw = & az containerapp env show --name $ContainerAppsEnv --resource-group $ResourceGroup --only-show-errors -o json 2>$null
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace(($existingEnvRaw -join ""))) {
    Write-Host "Creating Container Apps Environment '$ContainerAppsEnv' in '$envLocation'..."
    & az containerapp env create `
        --name $ContainerAppsEnv `
        --resource-group $ResourceGroup `
        --location $envLocation `
        -o none
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to create Container Apps Environment '$ContainerAppsEnv'."
    }
    $envObj = Invoke-AzJson -Arguments @("containerapp", "env", "show", "--name", $ContainerAppsEnv, "--resource-group", $ResourceGroup)
}
else {
    $envObj = ($existingEnvRaw -join "`n") | ConvertFrom-Json
    $envLocation = Normalize-RegionName $envObj.location
    Write-Host "Container Apps Environment '$ContainerAppsEnv' already exists ($envLocation)."
}

$managedEnvironmentId = $envObj.id

# ============================================================
# 8. Create or Update Container App via ARM REST JSON Body
#    (Bypasses Windows cmd.exe parsing of &, =, ;, ?, % in secrets!)
# ============================================================
Write-Step "Deploying Container App '$ContainerAppName' via ARM REST API"

# Preserve any existing customDomains (e.g., api.gym.mohamedragheb.dev) on idempotent re-runs
$existingTransport = "http"
$existingCustomDomains = $null
$existingAppRaw = & az containerapp show --name $ContainerAppName --resource-group $ResourceGroup --only-show-errors -o json 2>$null
if ($LASTEXITCODE -eq 0 -and -not [string]::IsNullOrWhiteSpace(($existingAppRaw -join ""))) {
    $existingApp = ($existingAppRaw -join "`n") | ConvertFrom-Json
    if ($null -ne $existingApp.properties.configuration.ingress) {
        if (-not [string]::IsNullOrWhiteSpace($existingApp.properties.configuration.ingress.transport)) {
            $existingTransport = $existingApp.properties.configuration.ingress.transport.ToLowerInvariant()
        }
        if ($null -ne $existingApp.properties.configuration.ingress.customDomains) {
            $existingCustomDomains = @($existingApp.properties.configuration.ingress.customDomains)
        }
    }
    Write-Host "Updating existing Container App '$ContainerAppName' (current state: $($existingApp.properties.provisioningState))."
}
else {
    Write-Host "Creating new Container App '$ContainerAppName'..."
}

$secretsList = @(
    @{ name = "acr-password"; value = $acrPassword },
    @{ name = "jwt-private-key-base64"; value = $envVars["JWT__PRIVATE_KEY__BASE64"] },
    @{ name = "jwt-public-key-base64"; value = $envVars["JWT__PUBLIC__KEY__BASE64"] },
    @{ name = "db-connection-string"; value = $envVars["ConnectionStrings__DefaultConnection"] },
    @{ name = "redis-connection-string"; value = $envVars["ConnectionStrings__Redis"] },
    @{ name = "resend-api-key"; value = $envVars["RESEND_API_KEY"] },
    @{ name = "google-client-secret"; value = $envVars["GOOGLE__CLIENTSECRET"] }
)

$envList = @(
    @{ name = "ASPNETCORE_ENVIRONMENT"; value = $aspNetEnv },
    @{ name = "ASPNETCORE_HTTP_PORTS"; value = "$targetPort" },
    @{ name = "JWT__ISSUER"; value = $envVars["JWT__ISSUER"] },
    @{ name = "JWT__AUDIENCE"; value = $envVars["JWT__AUDIENCE"] },
    @{ name = "JWT__KEY_ID"; value = $envVars["JWT__KEY_ID"] },
    @{ name = "JWT__ACCESS_TOKEN_MINUTES"; value = $jwtAccessMinutes },
    @{ name = "JWT__REFRESH_TOKEN_DAYS"; value = $jwtRefreshDays },
    @{ name = "JWT__PRIVATE_KEY__BASE64"; secretRef = "jwt-private-key-base64" },
    @{ name = "JWT__PUBLIC__KEY__BASE64"; secretRef = "jwt-public-key-base64" },
    @{ name = "ConnectionStrings__DefaultConnection"; secretRef = "db-connection-string" },
    @{ name = "ConnectionStrings__Redis"; secretRef = "redis-connection-string" },
    @{ name = "EMAIL__VERIFICATIONURL"; value = $envVars["EMAIL__VERIFICATIONURL"] },
    @{ name = "RESEND_API_KEY"; secretRef = "resend-api-key" },
    @{ name = "GOOGLE__CLIENTID"; value = $envVars["GOOGLE__CLIENTID"] },
    @{ name = "GOOGLE__CLIENTSECRET"; secretRef = "google-client-secret" }
)

foreach ($optKey in @("EMAIL__RESETPASSWORDURL", "EMAIL__FROMEMAIL", "EMAIL__FROMNAME")) {
    if ($envVars.ContainsKey($optKey) -and -not [string]::IsNullOrWhiteSpace($envVars[$optKey])) {
        $envList += @{ name = $optKey; value = $envVars[$optKey] }
    }
}

$ingressConfig = [ordered]@{
    external      = $true
    targetPort    = $targetPort
    transport     = $existingTransport
    allowInsecure = $false
}
if ($null -ne $existingCustomDomains -and @($existingCustomDomains).Count -gt 0) {
    $ingressConfig["customDomains"] = @($existingCustomDomains)
}

$payload = [ordered]@{
    location   = $envObj.location
    properties = [ordered]@{
        managedEnvironmentId = $managedEnvironmentId
        workloadProfileName  = "Consumption"
        configuration        = [ordered]@{
            activeRevisionsMode = "Single"
            ingress             = $ingressConfig
            registries          = @(
                [ordered]@{
                    server            = $acrLoginServer
                    username          = $acrUsername
                    passwordSecretRef = "acr-password"
                }
            )
            secrets             = $secretsList
        }
        template             = [ordered]@{
            containers = @(
                [ordered]@{
                    name      = $ContainerAppName
                    image     = $fullImage
                    env       = $envList
                    resources = [ordered]@{
                        cpu    = 0.25
                        memory = "0.5Gi"
                    }
                }
            )
            scale      = [ordered]@{
                minReplicas = 0
                maxReplicas = 1
                rules       = @(
                    [ordered]@{
                        name = "http-scaler"
                        http = [ordered]@{
                            metadata = [ordered]@{
                                concurrentRequests = "10"
                            }
                        }
                    }
                )
            }
        }
    }
}

$armUri = "https://management.azure.com/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroup/providers/Microsoft.App/containerApps/${ContainerAppName}?api-version=2025-07-01"
$tempPayloadPath = Join-Path ([System.IO.Path]::GetTempPath()) ("gym-api-deploy-" + [guid]::NewGuid().ToString("N") + ".json")

try {
    $jsonBody = $payload | ConvertTo-Json -Depth 20
    [System.IO.File]::WriteAllText($tempPayloadPath, $jsonBody, (New-Object System.Text.UTF8Encoding($false)))

    Write-Host "Applying ARM PUT payload ($($secretsList.Count) secrets, $($envList.Count) env vars)..."
    & az rest `
        --method PUT `
        --uri $armUri `
        --headers "Content-Type=application/json" `
        --body "@$tempPayloadPath" `
        --only-show-errors `
        -o none
    if ($LASTEXITCODE -ne 0) {
        throw "ARM PUT failed for Container App '$ContainerAppName'."
    }
}
finally {
    if (Test-Path -LiteralPath $tempPayloadPath) {
        Remove-Item -LiteralPath $tempPayloadPath -Force -ErrorAction SilentlyContinue
    }
}

Write-Step "Waiting for Container App provisioning to succeed"
$finalApp = Wait-ForContainerAppProvisioning -AppName $ContainerAppName -RgName $ResourceGroup

$fqdn = $finalApp.properties.configuration.ingress.fqdn
$latestRev = $finalApp.properties.latestRevisionName
$revObj = $null
$revDeadline = (Get-Date).AddSeconds(120)
do {
    $revList = Invoke-AzJson -Arguments @("containerapp", "revision", "list", "--name", $ContainerAppName, "--resource-group", $ResourceGroup)
    $revObj = $revList | Where-Object { $_.name -eq $latestRev } | Select-Object -First 1
    $revProvCheck = if ($revObj -and $revObj.properties.PSObject.Properties.Name -contains "provisioningState") { $revObj.properties.provisioningState } else { "unknown" }
    if ($revProvCheck -eq "Provisioned" -or $revProvCheck -eq "Failed") {
        break
    }
    Write-Host "  Waiting for revision '$latestRev' (provisioning=$revProvCheck)..."
    Start-Sleep -Seconds 5
} while ((Get-Date) -lt $revDeadline)

$customHost = $null
if ($null -ne $finalApp.properties.configuration.ingress.customDomains -and
    @($finalApp.properties.configuration.ingress.customDomains).Count -gt 0) {
    $customHost = @($finalApp.properties.configuration.ingress.customDomains)[0].name
}
$healthBaseUrl = if ($customHost) { "https://$customHost" } else { "https://$fqdn" }
$healthUrl = "$healthBaseUrl/health"

Write-Step "Deployment Complete"
Write-Host "Resource Group  : $ResourceGroup" -ForegroundColor Green
Write-Host "Region (App)    : $($finalApp.location)" -ForegroundColor Green
Write-Host "ACR             : $AcrName ($acrLoginServer)" -ForegroundColor Green
Write-Host "Image           : $fullImage" -ForegroundColor Green
Write-Host "Container App   : $ContainerAppName ($($finalApp.properties.provisioningState))" -ForegroundColor Green
$revProv = if ($revObj -and $revObj.properties.PSObject.Properties.Name -contains "provisioningState") { $revObj.properties.provisioningState } else { "unknown" }
$revHealth = if ($revObj -and $revObj.properties.PSObject.Properties.Name -contains "healthState") { $revObj.properties.healthState } else { "unknown" }
$revRun = if ($revObj -and $revObj.properties.PSObject.Properties.Name -contains "runningState") { $revObj.properties.runningState } else { "unknown" }
$revReplicas = if ($revObj -and $revObj.properties.PSObject.Properties.Name -contains "replicas") { $revObj.properties.replicas } else { 0 }
Write-Host "Latest Revision : $latestRev (provisioning=$revProv, health=$revHealth, running=$revRun, replicas=$revReplicas)" -ForegroundColor Green
Write-Host "FQDN            : $fqdn" -ForegroundColor Green
if ($customHost) {
    Write-Host "Custom Domain   : https://$customHost" -ForegroundColor Green
}
Write-Host "Health Check    : $healthUrl" -ForegroundColor Green

if ($revProv -ne "Provisioned") {
    throw "Revision '$latestRev' did not reach Provisioned state (actual: $revProv)."
}
if ($revHealth -eq "Unhealthy") {
    throw "Revision '$latestRev' reported Unhealthy healthState."
}

Write-Step "Verifying live health endpoint: $healthUrl"
$healthOk = $false
for ($attempt = 1; $attempt -le 3; $attempt++) {
    try {
        $resp = Invoke-WebRequest -Uri $healthUrl -Method Get -TimeoutSec 30 -UseBasicParsing
        if ($resp.StatusCode -eq 200) {
            Write-Host "Health check passed (HTTP $($resp.StatusCode): $($resp.Content.Trim()))." -ForegroundColor Green
            $healthOk = $true
            break
        }
    }
    catch {
        Write-Warning "Health check attempt $attempt/3 failed: $($_.Exception.Message)"
        if ($attempt -lt 3) {
            Start-Sleep -Seconds 5
        }
    }
}
if (-not $healthOk) {
    throw "Post-deployment health check failed for '$healthUrl'."
}

if (-not $customHost) {
    Write-Host "`nNext step: Run .\scripts\domain-setup.ps1 to configure custom domain DNS records on name.com." -ForegroundColor Yellow
}
