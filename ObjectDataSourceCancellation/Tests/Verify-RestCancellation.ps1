param(
    [Parameter(Mandatory = $true)]
    [string] $ServiceLogPath,
    [string] $ServiceUrl = 'http://127.0.0.1:5267'
)

$ErrorActionPreference = 'Stop'
$ServiceLogPath = (Resolve-Path -LiteralPath $ServiceLogPath).Path
$api = $ServiceUrl.TrimEnd('/') + '/api/reports'
$clientId = $null

function Invoke-Api([string] $Method, [string] $Path, $Body) {
    $arguments = @{
        Method = $Method
        Uri = "$api/$Path"
        TimeoutSec = 20
    }
    if ($null -ne $Body) {
        $arguments.ContentType = 'application/json'
        $arguments.Body = ConvertTo-Json -InputObject $Body -Depth 10
    }
    Invoke-RestMethod @arguments
}

function Wait-Until([scriptblock] $Condition, [int] $TimeoutSeconds, [string] $Failure) {
    $deadline = [DateTime]::UtcNow.AddSeconds($TimeoutSeconds)
    do {
        if (& $Condition) { return }
        Start-Sleep -Milliseconds 200
    } while ([DateTime]::UtcNow -lt $deadline)
    throw $Failure
}

function Test-Log([string] $Message) {
    (Get-Content -LiteralPath $ServiceLogPath -Raw).Contains($Message)
}

function Assert-SingleLog([string] $Message) {
    $count = [regex]::Matches((Get-Content -LiteralPath $ServiceLogPath -Raw), [regex]::Escape($Message)).Count
    if ($count -ne 1) {
        throw "Expected one '$Message' log entry, but found $count."
    }
}

function Start-Document {
    $runId = [Guid]::NewGuid().ToString()
    $instance = Invoke-Api POST "clients/$clientId/instances" @{
        report = 'Cars.trdp'
        parameterValues = @{ RunId = $runId }
    }
    $instanceId = $instance.instanceId
    $document = Invoke-Api POST "clients/$clientId/instances/$instanceId/documents" @{
        format = 'HTML5Interactive'
        deviceInfo = @{}
        useCache = $false
    }
    [pscustomobject]@{
        RunId = $runId
        Path = "clients/$clientId/instances/$instanceId/documents/$($document.documentId)"
    }
}

function Assert-CarsDocument($Document) {
    Wait-Until {
        $info = Invoke-Api GET "$($Document.Path)/info" $null
        if ($info.errors) { throw ($info.errors | ConvertTo-Json -Depth 10) }
        $info.documentReady
    } 60 "Document $($Document.RunId) did not finish."

    $page = Invoke-Api GET "$($Document.Path)/pages/1" $null
    $content = $page | ConvertTo-Json -Depth 20
    foreach ($manufacturer in @('Honda', 'Nissan', 'BMW', 'Mazda', 'Audi', 'Renault', 'Lotus')) {
        if (-not $content.Contains($manufacturer)) {
            throw "Rendered document is missing $manufacturer."
        }
    }
    if (-not (Test-Log "Cars retrieval $($Document.RunId): completed (7 rows).")) {
        throw 'The server did not confirm successful retrieval of all seven rows.'
    }
}

try {
    $null = Invoke-Api GET 'version' $null
    $client = Invoke-Api POST 'clients' @{}
    $clientId = $client.clientId
    $canceled = Start-Document
    Wait-Until { Test-Log "Cars retrieval $($canceled.RunId): loaded Honda NSX GT (1/7)" } 20 'The first car was not retrieved.'

    $independent = Start-Document
    Wait-Until { Test-Log "Cars retrieval $($independent.RunId): started" } 20 'Independent retrieval did not start.'

    $null = Invoke-Api DELETE $canceled.Path $null
    Wait-Until { Test-Log "Cars retrieval $($canceled.RunId): canceled." } 15 'DELETE did not cancel data retrieval.'
    if (Test-Log "Cars retrieval $($canceled.RunId): completed") {
        throw 'The canceled retrieval incorrectly completed.'
    }
    if (Test-Log "Cars retrieval $($canceled.RunId): loaded Lotus Exige") {
        throw 'The canceled retrieval loaded all cars.'
    }
    Assert-SingleLog "Cars retrieval $($canceled.RunId): loaded Honda NSX GT (1/7)"
    Assert-SingleLog "Cars retrieval $($canceled.RunId): canceled."
    Write-Output 'PASS: REST DELETE canceled work inside the data source.'

    Assert-CarsDocument $independent
    Assert-SingleLog "Cars retrieval $($independent.RunId): completed (7 rows)."
    Write-Output 'PASS: The independent report completed with all seven cars.'

    $fresh = Start-Document
    Assert-CarsDocument $fresh
    Write-Output 'PASS: A fresh report completed after cancellation.'
}
finally {
    if ($clientId) {
        try {
            $null = Invoke-Api DELETE "clients/$clientId" $null
        }
        catch {
            Write-Warning "Could not release the verification client: $_"
        }
    }
}
