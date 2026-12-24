# Runs the tests in blocks (groups of test namespaces), one after the other, each on the hidden desktop (Run-IsolatedTests.ps1) with a time limit
# of its own and a result file of its own. A block that hangs or is too slow costs only itself, not the whole run, and the PC is loaded in
# short stretches. At the end a table shows every block (tests, passed, failed, time) and every failed test with its first message; the
# slowest tests and a CSV of all results are kept in the results folder.
#
#   .\tools\Run-TestBlocks.ps1 -Framework net48
#   .\tools\Run-TestBlocks.ps1 -Framework net8.0-windows -Only Forms,Styles -TimeoutMinutes 20 -NoBuild
param(
    [ValidateSet('net48', 'net8.0-windows')][string]$Framework = 'net48',
    [string[]]$Only = @(),
    [int]$TimeoutMinutes = 12,
    [switch]$NoBuild
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'ErikwnkWFUI.Tests'
$results = Join-Path $project 'TestResults\blocks'
$ns = 'ErikwnkWFUI.Tests.'

# Name -> the parts of the full test names that belong to it, after 'ErikwnkWFUI.Tests.' (a part is contained in the name: FullyQualifiedName~part).
$blocks = [ordered]@{
    'Forms'          = @('Forms')
    'TabControl'     = @('Controls.TabControl')
    'DataGridView'   = @('Controls.DataGridView')
    'Labels'         = @('Controls.Labels')
    'Lists'          = @('Controls.ListBox', 'Controls.ListView', 'Controls.FileDragTests')
    'Styles'         = @('Styles')
    'Popups'         = @('Controls.ToastForm', 'Controls.InfoPopupForm')
    'Inputs'         = @('Controls.TextBoxes', 'Controls.NumericUpDown', 'Controls.ComboBox')
    'Progress'       = @('Controls.ProgressBars', 'Controls.Spinners')
    'Sliders'        = @('Controls.TrackBars', 'Controls.SeekBars', 'Controls.VolumeControls')
    'Buttons'        = @('Controls.Buttons', 'Controls.TitleBar', 'Controls.Symbols')
    'Switches'       = @('Controls.CheckBox', 'Controls.RadioButtons', 'Controls.ToggleSwitches')
    'Containers'     = @('Controls.Panels', 'Controls.PropertyTables', 'Controls.ContextMenuStrip', 'Controls.GroupBoxCheckTests', 'Controls.PropertyTableWheelTests')
    'Helpers'        = @('Helpers')
    'Rest'           = @('Localization', 'Infrastructure', 'Docs',
                         'Controls.ColorSetControlsTests', 'Controls.ColumnDragStateTests', 'Controls.ColumnFeatureSwitchTests',
                         'Controls.ColumnLayoutMathTests', 'Controls.FocusReleaseWatcherTests', 'Controls.NativePartsThemeTests',
                         'Controls.EveryControlEdgeCaseTests', 'Controls.DataEdgeCaseTests', 'Controls.ResizeRepaintTests', 'Controls.SecondPassBugTests')
}

if ($Only.Count -gt 0) {
    foreach ($name in $Only) { if (-not $blocks.Contains($name)) { throw "No block '$name'. Blocks: $($blocks.Keys -join ', ')" } }
}

if (-not $NoBuild) {
    dotnet build $project -f $Framework -v q -m:2 -nodeReuse:false
    if ($LASTEXITCODE -ne 0) { throw 'The build failed.' }
}

New-Item -ItemType Directory -Force $results | Out-Null
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$summary = @()
$failures = @()
$all = New-Object System.Collections.Generic.List[object]

foreach ($name in $blocks.Keys) {
    if ($Only.Count -gt 0 -and $Only -notcontains $name) { continue }

    $file = "$name-$Framework-$stamp.trx"
    $filter = ($blocks[$name] | ForEach-Object { "FullyQualifiedName~$ns$_" }) -join '|'
    $arguments = "ErikwnkWFUI.Tests -f $Framework --no-build --filter `"$filter`" --logger `"trx;LogFileName=$file`" --results-directory `"$results`" --blame-hang-timeout 2m --blame-hang-dump-type none"

    $started = Get-Date
    Write-Host ("[{0:HH:mm:ss}] {1} ..." -f $started, $name)
    $null = & (Join-Path $PSScriptRoot 'Run-IsolatedTests.ps1') -Arguments $arguments -WorkingDirectory $root -TimeoutSeconds ($TimeoutMinutes * 60)
    $seconds = [int]((Get-Date) - $started).TotalSeconds

    # A test that hangs for two minutes ends the run (blame); the sequence file names the tests that had started and not finished.
    $sequence = Get-ChildItem $results -Recurse -Filter 'Sequence_*.xml' -ErrorAction SilentlyContinue | Where-Object { $_.LastWriteTime -ge $started }
    foreach ($item in $sequence) {
        [xml]$order = Get-Content $item.FullName -Raw
        @($order.TestSequence.Test | Where-Object { $_.Completed -eq 'False' }) | ForEach-Object {
            $failures += [pscustomobject]@{ Block = $name; Test = $_.Name; Message = 'Hung or crashed while running (see the sequence file)' }
        }
    }

    $path = Join-Path $results $file
    if (-not (Test-Path $path)) {
        $summary += [pscustomobject]@{ Block = $name; Tests = '-'; Passed = '-'; Failed = '-'; Seconds = $seconds; State = 'NO RESULT (time limit or crash)' }
        continue
    }

    [xml]$xml = Get-Content $path -Raw
    $rows = @($xml.TestRun.Results.UnitTestResult)
    $failed = @($rows | Where-Object { $_.outcome -eq 'Failed' })
    $passed = @($rows | Where-Object { $_.outcome -eq 'Passed' })

    foreach ($row in $rows) {
        $all.Add([pscustomobject]@{ Block = $name; Test = $row.testName; Outcome = $row.outcome; Seconds = $(if ($row.duration) { [math]::Round(([TimeSpan]$row.duration).TotalSeconds, 2) } else { 0 }) })
    }

    foreach ($row in $failed) {
        $message = [string]$row.Output.ErrorInfo.Message
        $failures += [pscustomobject]@{ Block = $name; Test = $row.testName; Message = ($message -split "`r?`n" | Select-Object -First 1) }
    }

    # A test host that dies (a stack overflow, say) leaves a result with the tests that had finished, all of them green: the outcome of the
    # run is what says it.
    $state = $(if ($failed.Count -gt 0) { 'FAILED' } elseif ($xml.TestRun.ResultSummary.outcome -ne 'Completed') { 'CRASHED (not all tests ran)' } else { 'ok' })

    $summary += [pscustomobject]@{ Block = $name; Tests = $rows.Count; Passed = $passed.Count; Failed = $failed.Count; Seconds = $seconds; State = $state }
}

Write-Host ''
$summary | Format-Table -AutoSize | Out-String -Width 200 | Write-Host

if ($failures.Count -gt 0) {
    Write-Host 'Failed tests:'
    $failures | ForEach-Object { Write-Host ("  [{0}] {1}`n      {2}" -f $_.Block, $_.Test, $_.Message) }
}

$csv = Join-Path $results "all-$Framework-$stamp.csv"
$all | Export-Csv -NoTypeInformation -Encoding UTF8 $csv
Write-Host ''
Write-Host 'Slowest tests:'
$all | Sort-Object Seconds -Descending | Select-Object -First 10 | ForEach-Object { Write-Host ("  {0,6:N1} s  [{1}] {2}" -f $_.Seconds, $_.Block, $_.Test) }
Write-Host ("All results: {0}" -f $csv)
