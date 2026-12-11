#!/usr/bin/env bash
set -euo pipefail
script_dir="$(CDPATH= cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
if ! command -v pwsh >/dev/null 2>&1; then
    printf '%s\n' 'PowerShell 7.2 or newer (pwsh) is required. Install it before running this script.' >&2
    exit 127
fi
exec pwsh -NoLogo -NoProfile -NonInteractive -File "$script_dir/Convert-DocumentationApiToMarkdown.ps1" "$@"