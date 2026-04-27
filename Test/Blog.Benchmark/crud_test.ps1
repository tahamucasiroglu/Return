$ErrorActionPreference = "Continue"
$testRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$parentRoot = Split-Path -Parent $testRoot

$variants = @(
    @{ Name = "AutoMapper_Serilog_Return"; Port = 5001 }
    @{ Name = "AutoMapper_Serilog_Pure";   Port = 5002 }
    @{ Name = "AutoMapper_MEL_Return";     Port = 5003 }
    @{ Name = "AutoMapper_MEL_Pure";       Port = 5004 }
    @{ Name = "AutoMapper_None_Return";    Port = 5005 }
    @{ Name = "AutoMapper_None_Pure";      Port = 5006 }
    @{ Name = "Mapster_Serilog_Return";    Port = 5007 }
    @{ Name = "Mapster_Serilog_Pure";      Port = 5008 }
    @{ Name = "Mapster_MEL_Return";        Port = 5009 }
    @{ Name = "Mapster_MEL_Pure";          Port = 5010 }
    @{ Name = "Mapster_None_Return";       Port = 5011 }
    @{ Name = "Mapster_None_Pure";         Port = 5012 }
    @{ Name = "Default_Serilog_Return";    Port = 5013 }
    @{ Name = "Default_Serilog_Pure";      Port = 5014 }
    @{ Name = "Default_MEL_Return";        Port = 5015 }
    @{ Name = "Default_MEL_Pure";          Port = 5016 }
    @{ Name = "Default_None_Return";       Port = 5017 }
    @{ Name = "Default_None_Pure";         Port = 5018 }
)

$passCount = 0
$failCount = 0
$results = @()

foreach ($v in $variants) {
    $name = $v.Name
    $port = $v.Port
    $apiDir = Join-Path $testRoot "$name\Api"
    $testResult = @{ Name = $name; Port = $port; Tests = @{}; Success = $true; Errors = @() }

    Write-Host "`n========== $name (port $port) ==========" -ForegroundColor Cyan

    # Start server
    $proc = $null
    try {
        $proc = Start-Process -FilePath "dotnet" -ArgumentList "run --project `"$apiDir`"" -NoNewWindow -PassThru -RedirectStandardOutput "$env:TEMP\return_test_$port.log" -RedirectStandardError "$env:TEMP\return_test_$port_err.log"

        # Wait for server
        $ready = $false
        for ($i = 0; $i -lt 60; $i++) {
            Start-Sleep -Milliseconds 500
            try {
                $r = Invoke-WebRequest -Uri "http://localhost:$port/api/blog" -Method GET -TimeoutSec 2 -ErrorAction Stop
                $ready = $true
                break
            } catch {}
        }

        if (!$ready) {
            Write-Host "  SERVER START: FAIL (timeout)" -ForegroundColor Red
            $testResult.Success = $false
            $testResult.Errors += "Server did not start in 30s"
            $failCount++
            $results += $testResult
            if ($proc -and !$proc.HasExited) { Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue }
            continue
        }

        Write-Host "  SERVER START: OK" -ForegroundColor Green

        # TEST 1: POST /api/blog (Add)
        try {
            $body = @{ title = "Test Blog $name"; content = "Test content from CRUD test"; author = "TestBot" } | ConvertTo-Json
            $addResp = Invoke-RestMethod -Uri "http://localhost:$port/api/blog" -Method POST -Body $body -ContentType "application/json" -TimeoutSec 10
            if ($addResp.status -eq $true -and $addResp.data) {
                Write-Host "  ADD (POST):      OK - id=$($addResp.data.id), title=$($addResp.data.title)" -ForegroundColor Green
                $testResult.Tests["Add"] = "PASS"
                $blogId = $addResp.data.id
            } else {
                Write-Host "  ADD (POST):      FAIL - status=$($addResp.status), no data" -ForegroundColor Red
                $testResult.Tests["Add"] = "FAIL"
                $testResult.Success = $false
                $testResult.Errors += "Add returned status=false or no data"
                $blogId = $null
            }
        } catch {
            Write-Host "  ADD (POST):      FAIL - $($_.Exception.Message)" -ForegroundColor Red
            $testResult.Tests["Add"] = "FAIL"
            $testResult.Success = $false
            $testResult.Errors += "Add exception: $($_.Exception.Message)"
            $blogId = $null
        }

        # TEST 2: GET /api/blog (GetAll)
        try {
            $allResp = Invoke-RestMethod -Uri "http://localhost:$port/api/blog" -Method GET -TimeoutSec 10
            if ($allResp.status -eq $true) {
                $count = 0
                if ($allResp.data) { $count = @($allResp.data).Count }
                Write-Host "  GetAll (GET):    OK - $count blogs returned" -ForegroundColor Green
                $testResult.Tests["GetAll"] = "PASS"
            } else {
                Write-Host "  GetAll (GET):    FAIL - status=$($allResp.status)" -ForegroundColor Red
                $testResult.Tests["GetAll"] = "FAIL"
                $testResult.Success = $false
                $testResult.Errors += "GetAll returned status=false"
            }
        } catch {
            Write-Host "  GetAll (GET):    FAIL - $($_.Exception.Message)" -ForegroundColor Red
            $testResult.Tests["GetAll"] = "FAIL"
            $testResult.Success = $false
            $testResult.Errors += "GetAll exception: $($_.Exception.Message)"
        }

        # TEST 3: GET /api/blog/{id} (GetById)
        if ($blogId) {
            try {
                $oneResp = Invoke-RestMethod -Uri "http://localhost:$port/api/blog/$blogId" -Method GET -TimeoutSec 10
                if ($oneResp.status -eq $true -and $oneResp.data.id -eq $blogId) {
                    Write-Host "  GetById (GET):   OK - id=$($oneResp.data.id), title=$($oneResp.data.title)" -ForegroundColor Green
                    $testResult.Tests["GetById"] = "PASS"
                } else {
                    Write-Host "  GetById (GET):   FAIL - status=$($oneResp.status)" -ForegroundColor Red
                    $testResult.Tests["GetById"] = "FAIL"
                    $testResult.Success = $false
                    $testResult.Errors += "GetById returned wrong data"
                }
            } catch {
                Write-Host "  GetById (GET):   FAIL - $($_.Exception.Message)" -ForegroundColor Red
                $testResult.Tests["GetById"] = "FAIL"
                $testResult.Success = $false
                $testResult.Errors += "GetById exception: $($_.Exception.Message)"
            }
        } else {
            Write-Host "  GetById (GET):   SKIP (no blog id)" -ForegroundColor Yellow
            $testResult.Tests["GetById"] = "SKIP"
        }

        # TEST 4: GET /api/blog/99999 (Not Found)
        try {
            $nfResp = Invoke-WebRequest -Uri "http://localhost:$port/api/blog/99999" -Method GET -TimeoutSec 10 -ErrorVariable nfErr
            Write-Host "  NotFound (GET):  FAIL - expected 404, got $($nfResp.StatusCode)" -ForegroundColor Red
            $testResult.Tests["NotFound"] = "FAIL"
            $testResult.Success = $false
        } catch {
            if ($_.Exception.Response.StatusCode -eq 404) {
                $nfBody = $_.ErrorDetails.Message | ConvertFrom-Json
                Write-Host "  NotFound (GET):  OK - 404, message=$($nfBody.message)" -ForegroundColor Green
                $testResult.Tests["NotFound"] = "PASS"
            } else {
                Write-Host "  NotFound (GET):  FAIL - expected 404, got $($_.Exception.Response.StatusCode)" -ForegroundColor Red
                $testResult.Tests["NotFound"] = "FAIL"
                $testResult.Success = $false
            }
        }

        # TEST 5: DELETE /api/blog/{id}
        if ($blogId) {
            try {
                $delResp = Invoke-RestMethod -Uri "http://localhost:$port/api/blog/$blogId" -Method DELETE -TimeoutSec 10
                if ($delResp.status -eq $true) {
                    Write-Host "  Delete (DELETE): OK - blog $blogId deleted" -ForegroundColor Green
                    $testResult.Tests["Delete"] = "PASS"
                } else {
                    Write-Host "  Delete (DELETE): FAIL - status=$($delResp.status)" -ForegroundColor Red
                    $testResult.Tests["Delete"] = "FAIL"
                    $testResult.Success = $false
                }
            } catch {
                Write-Host "  Delete (DELETE): FAIL - $($_.Exception.Message)" -ForegroundColor Red
                $testResult.Tests["Delete"] = "FAIL"
                $testResult.Success = $false
            }
        } else {
            Write-Host "  Delete (DELETE): SKIP (no blog id)" -ForegroundColor Yellow
            $testResult.Tests["Delete"] = "SKIP"
        }

        # TEST 6: Verify deleted (should be 404)
        if ($blogId) {
            try {
                $vResp = Invoke-WebRequest -Uri "http://localhost:$port/api/blog/$blogId" -Method GET -TimeoutSec 10 -ErrorVariable vErr
                Write-Host "  VerifyDel (GET): FAIL - expected 404, got $($vResp.StatusCode)" -ForegroundColor Red
                $testResult.Tests["VerifyDelete"] = "FAIL"
                $testResult.Success = $false
            } catch {
                if ($_.Exception.Response.StatusCode -eq 404) {
                    Write-Host "  VerifyDel (GET): OK - 404 after delete" -ForegroundColor Green
                    $testResult.Tests["VerifyDelete"] = "PASS"
                } else {
                    Write-Host "  VerifyDel (GET): FAIL - expected 404, got $($_.Exception.Response.StatusCode)" -ForegroundColor Red
                    $testResult.Tests["VerifyDelete"] = "FAIL"
                    $testResult.Success = $false
                }
            }
        }

    } finally {
        if ($proc -and !$proc.HasExited) {
            Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
        }
    }

    if ($testResult.Success) {
        $passCount++
        Write-Host "  RESULT: ALL PASSED" -ForegroundColor Green
    } else {
        $failCount++
        Write-Host "  RESULT: FAILED" -ForegroundColor Red
    }

    $results += $testResult
}

# Summary
Write-Host "`n`n========== SUMMARY ==========" -ForegroundColor Cyan
Write-Host "Passed: $passCount / $($passCount + $failCount)" -ForegroundColor $(if ($failCount -eq 0) { "Green" } else { "Yellow" })
Write-Host "Failed: $failCount / $($passCount + $failCount)`n" -ForegroundColor $(if ($failCount -eq 0) { "Green" } else { "Red" })

Write-Host "| # | Variant | Add | GetAll | GetById | NotFound | Delete | VerifyDel | Result |"
Write-Host "|---|---------|-----|--------|---------|----------|--------|-----------|--------|"
for ($i = 0; $i -lt $results.Count; $i++) {
    $r = $results[$i]
    $add = if ($r.Tests["Add"]) { $r.Tests["Add"] } else { "-" }
    $ga = if ($r.Tests["GetAll"]) { $r.Tests["GetAll"] } else { "-" }
    $gi = if ($r.Tests["GetById"]) { $r.Tests["GetById"] } else { "-" }
    $nf = if ($r.Tests["NotFound"]) { $r.Tests["NotFound"] } else { "-" }
    $del = if ($r.Tests["Delete"]) { $r.Tests["Delete"] } else { "-" }
    $vd = if ($r.Tests["VerifyDelete"]) { $r.Tests["VerifyDelete"] } else { "-" }
    $res = if ($r.Success) { "PASS" } else { "FAIL" }
    Write-Host "| $($i+1) | $($r.Name) | $add | $ga | $gi | $nf | $del | $vd | $res |"
}

if ($failCount -eq 0) {
    Write-Host "`nAll 18 variants passed all CRUD tests!" -ForegroundColor Green
} else {
    Write-Host "`n$failCount variant(s) failed!" -ForegroundColor Red
    foreach ($r in $results) {
        if (!$r.Success) {
            Write-Host "  $($r.Name): $($r.Errors -join ', ')" -ForegroundColor Red
        }
    }
}
