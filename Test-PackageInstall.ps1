$python = if ($env:OS -eq 'Windows_NT') { 'python' } else { 'python3' }
if ($args.Count -eq 0) {
    & $python "$PSScriptRoot/Tools/smoke_install.py" --local-release
} else {
    & $python "$PSScriptRoot/Tools/smoke_install.py" @args
}
exit $LASTEXITCODE
