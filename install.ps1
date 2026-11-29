# Points Handy at HandyPaste.exe (paste_method = external_script) and restarts Handy.
# Undo: run with -Undo to restore the backed-up settings.
param([switch]$Undo)

$f      = "$env:APPDATA\com.pais.handy\settings_store.json"
$bak    = "$f.bak-before-moonlight"
$exe    = "$env:LOCALAPPDATA\Handy\handy.exe"
$helper = "$env:LOCALAPPDATA\HandyMoonlight\HandyPaste.exe"

Stop-Process -Name handy -Force -ErrorAction SilentlyContinue
Start-Sleep 2

if ($Undo) {
    Copy-Item $bak $f -Force
} else {
    if (-not (Test-Path $bak)) { Copy-Item $f $bak }
    $j = Get-Content $f -Raw
    $escaped = $helper.Replace('\', '\\')
    $j = [regex]::Replace($j, '"paste_method":\s*"[a-z_]+"', '"paste_method": "external_script"')
    $j = [regex]::Replace($j, '"external_script_path":\s*(null|"[^"]*")', '"external_script_path": "' + $escaped + '"')
    [IO.File]::WriteAllText($f, $j, (New-Object Text.UTF8Encoding $false))
}

(Get-Content $f -Raw | ConvertFrom-Json).settings | Select-Object paste_method, external_script_path | Format-List

# Relaunch Handy in the logged-in desktop session (not this remote shell).
schtasks /create /tn HandyRestart /tr "`"$exe`"" /sc once /st 23:59 /it /f | Out-Null
schtasks /run /tn HandyRestart | Out-Null
Start-Sleep 4
schtasks /delete /tn HandyRestart /f | Out-Null
Get-Process handy -ErrorAction SilentlyContinue | Select-Object Id, SessionId
