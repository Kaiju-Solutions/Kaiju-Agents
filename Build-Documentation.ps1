[CmdletBinding()]
param(
    [string] $OutputPath,
    [string] $DocFxPath,
    [switch] $SkipLinkCheck,
    [switch] $SkipOfflineMarkdown,
    [switch] $KeepTemporaryFiles
)

$ErrorActionPreference = "Stop"

$repositoryRoot = $PSScriptRoot
$documentationSource = Join-Path $repositoryRoot "Documentation"
$packageRoot = Join-Path $repositoryRoot "Packages/ca.kaijusolutions.agents"
$defaultOutputPath = Join-Path $packageRoot "Documentation~"
$docFxVersion = "2.59.4"
$docFxArchiveName = "docfx.zip"
$docFxDownloadUrl = "https://github.com/dotnet/docfx/releases/download/v$docFxVersion/$docFxArchiveName"
$docFxArchiveSha256 = "6de3058630cd89eeee8157d26a81d508a3ce5c0b64b0473c6360bf10a985a52b"

function Invoke-CheckedNativeCommand
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $Description,

        [Parameter(Mandatory = $true)]
        [string] $FilePath,

        [string[]] $ArgumentList = @(),

        [switch] $StreamOutput
    )

    Write-Host "$Description..."

    $startInfo = [System.Diagnostics.ProcessStartInfo]::new()
    $startInfo.FileName = $FilePath
    $startInfo.WorkingDirectory = (Get-Location).Path
    $startInfo.UseShellExecute = $false
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true
    $startInfo.CreateNoWindow = $true

    foreach ($argument in $ArgumentList)
    {
        $startInfo.ArgumentList.Add($argument)
    }

    $process = [System.Diagnostics.Process]::new()
    $process.StartInfo = $startInfo

    try
    {
        if (-not $process.Start())
        {
            throw "The process did not start."
        }
    }
    catch
    {
        $process.Dispose()
        throw "$Description could not start '$FilePath': $($_.Exception.Message)"
    }

    try
    {
        if ($StreamOutput)
        {
            $outputLineTask = $process.StandardOutput.ReadLineAsync()
            $errorLineTask = $process.StandardError.ReadLineAsync()
            while ($null -ne $outputLineTask -or $null -ne $errorLineTask)
            {
                if ($null -ne $outputLineTask -and $outputLineTask.IsCompleted)
                {
                    $line = $outputLineTask.GetAwaiter().GetResult()
                    $outputLineTask = if ($null -eq $line) { $null } else { $process.StandardOutput.ReadLineAsync() }
                    if ($null -ne $line)
                    {
                        Write-Host $line
                    }
                }
                if ($null -ne $errorLineTask -and $errorLineTask.IsCompleted)
                {
                    $line = $errorLineTask.GetAwaiter().GetResult()
                    $errorLineTask = if ($null -eq $line) { $null } else { $process.StandardError.ReadLineAsync() }
                    if ($null -ne $line)
                    {
                        Write-Host $line
                    }
                }
                if ($null -ne $outputLineTask -or $null -ne $errorLineTask)
                {
                    Start-Sleep -Milliseconds 50
                }
            }
            $process.WaitForExit()
            if ($process.ExitCode -ne 0)
            {
                throw "$Description failed with exit code $($process.ExitCode). Review the reported diagnostics above."
            }
            return
        }
        $standardOutputTask = $process.StandardOutput.ReadToEndAsync()
        $standardErrorTask = $process.StandardError.ReadToEndAsync()
        $process.WaitForExit()
        $standardOutput = $standardOutputTask.GetAwaiter().GetResult().TrimEnd()
        $standardError = $standardErrorTask.GetAwaiter().GetResult().TrimEnd()

        if ($process.ExitCode -eq 0)
        {
            if (-not [string]::IsNullOrWhiteSpace($standardOutput))
            {
                Write-Host $standardOutput
            }

            if (-not [string]::IsNullOrWhiteSpace($standardError))
            {
                Write-Warning $standardError
            }

            return
        }

        Write-Host ""
        Write-Host "$Description failed with exit code $($process.ExitCode)." -ForegroundColor Red
        $command = (@($FilePath) + $ArgumentList) -join " "
        Write-Host "Command: $command"

        if (-not [string]::IsNullOrWhiteSpace($standardError))
        {
            Write-Host ""
            Write-Host "Standard error:" -ForegroundColor Red
            Write-Host $standardError -ForegroundColor Red
        }

        if (-not [string]::IsNullOrWhiteSpace($standardOutput))
        {
            Write-Host ""
            Write-Host "Standard output:"
            Write-Host $standardOutput
        }

        if ([string]::IsNullOrWhiteSpace($standardError) -and
            [string]::IsNullOrWhiteSpace($standardOutput))
        {
            Write-Host ""
            Write-Host "The command did not report any diagnostic output." -ForegroundColor Yellow
        }

        throw "$Description failed with exit code $($process.ExitCode). Review the reported diagnostics above."
    }
    finally
    {
        $process.Dispose()
    }
}

function Remove-ExactDirectory
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $Path,

        [Parameter(Mandatory = $true)]
        [string] $ForbiddenPath
    )

    if (-not (Test-Path -LiteralPath $Path))
    {
        return
    }

    $resolvedPath = [System.IO.Path]::GetFullPath($Path).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
    $resolvedForbiddenPath = [System.IO.Path]::GetFullPath($ForbiddenPath).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
    $resolvedFileSystemRoot = [System.IO.Path]::GetPathRoot($resolvedPath).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
    $userProfile = [System.Environment]::GetFolderPath([System.Environment+SpecialFolder]::UserProfile)

    if ([string]::Equals($resolvedPath, $resolvedForbiddenPath, [System.StringComparison]::OrdinalIgnoreCase) -or
        [string]::Equals($resolvedPath, $resolvedFileSystemRoot, [System.StringComparison]::OrdinalIgnoreCase) -or
        (-not [string]::IsNullOrWhiteSpace($userProfile) -and
            [string]::Equals($resolvedPath, [System.IO.Path]::GetFullPath($userProfile).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar), [System.StringComparison]::OrdinalIgnoreCase)))
    {
        throw "Refusing to remove the protected directory '$resolvedPath'."
    }

    Remove-Item -LiteralPath $resolvedPath -Recurse -Force
}

function Resolve-DocFx
{
    if (-not [string]::IsNullOrWhiteSpace($DocFxPath))
    {
        if (Test-Path -LiteralPath $DocFxPath -PathType Leaf)
        {
            return (Resolve-Path -LiteralPath $DocFxPath).Path
        }

        $specifiedCommand = Get-Command $DocFxPath -ErrorAction SilentlyContinue
        if ($null -ne $specifiedCommand)
        {
            return $specifiedCommand.Source
        }

        throw "DocFX was not found at '$DocFxPath'."
    }

    if (-not [System.Runtime.InteropServices.RuntimeInformation]::IsOSPlatform([System.Runtime.InteropServices.OSPlatform]::Windows))
    {
        throw "Automatic DocFX provisioning currently supports Windows. Install DocFX and pass its executable with -DocFxPath."
    }

    $localApplicationData = [System.Environment]::GetFolderPath([System.Environment+SpecialFolder]::LocalApplicationData)
    if ([string]::IsNullOrWhiteSpace($localApplicationData))
    {
        throw "The local application data directory could not be resolved for the DocFX cache."
    }

    $cacheRoot = Join-Path $localApplicationData "KaijuSolutions/DocumentationTools/DocFX/$docFxVersion"
    $cachedExecutable = Join-Path $cacheRoot "docfx.exe"
    if (Test-Path -LiteralPath $cachedExecutable -PathType Leaf)
    {
        return $cachedExecutable
    }

    $cacheParent = Split-Path -Parent $cacheRoot
    New-Item -ItemType Directory -Path $cacheParent -Force | Out-Null
    $downloadDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ("Kaiju-DocFX-Download-" + [System.Guid]::NewGuid().ToString("N"))
    $archivePath = Join-Path $downloadDirectory $docFxArchiveName
    $extractionPath = Join-Path $downloadDirectory "extracted"

    try
    {
        New-Item -ItemType Directory -Path $downloadDirectory -Force | Out-Null
        Write-Host "Downloading DocFX $docFxVersion from $docFxDownloadUrl."
        Invoke-WebRequest -Uri $docFxDownloadUrl -OutFile $archivePath

        $actualHash = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($actualHash -cne $docFxArchiveSha256)
        {
            throw "DocFX archive verification failed. Expected '$docFxArchiveSha256' but received '$actualHash'."
        }

        Expand-Archive -LiteralPath $archivePath -DestinationPath $extractionPath -Force
        $extractedExecutable = Get-ChildItem -LiteralPath $extractionPath -Filter "docfx.exe" -File -Recurse | Select-Object -First 1
        if ($null -eq $extractedExecutable)
        {
            throw "The verified DocFX archive did not contain docfx.exe."
        }

        if (Test-Path -LiteralPath $cacheRoot)
        {
            Remove-ExactDirectory -Path $cacheRoot -ForbiddenPath $localApplicationData
        }

        New-Item -ItemType Directory -Path $cacheRoot -Force | Out-Null
        Copy-Item -Path (Join-Path $extractedExecutable.Directory.FullName "*") -Destination $cacheRoot -Recurse -Force
    }
    finally
    {
        if (Test-Path -LiteralPath $downloadDirectory)
        {
            Remove-ExactDirectory -Path $downloadDirectory -ForbiddenPath ([System.IO.Path]::GetTempPath())
        }
    }

    if (-not (Test-Path -LiteralPath $cachedExecutable -PathType Leaf))
    {
        throw "DocFX was downloaded but '$cachedExecutable' was not created."
    }

    return $cachedExecutable
}

function Copy-DocumentationInputs
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $StagingRoot
    )

    $stagedDocumentation = Join-Path $StagingRoot "Documentation"
    Copy-Item -LiteralPath $documentationSource -Destination $stagedDocumentation -Recurse -Force

    foreach ($transientName in @("api", "obj", "index.md", "license"))
    {
        $transientPath = Join-Path $stagedDocumentation $transientName
        if (Test-Path -LiteralPath $transientPath)
        {
            if (Test-Path -LiteralPath $transientPath -PathType Container)
            {
                Remove-ExactDirectory -Path $transientPath -ForbiddenPath $stagedDocumentation
            }
            else
            {
                Remove-Item -LiteralPath $transientPath -Force
            }
        }
    }

    $sourceFiles = Get-ChildItem -LiteralPath @((Join-Path $packageRoot "Runtime"), (Join-Path $packageRoot "Editor"), (Join-Path $packageRoot "Samples~")) -Filter "*.cs" -File -Recurse
    foreach ($sourceFile in $sourceFiles)
    {
        $relativePath = [System.IO.Path]::GetRelativePath($repositoryRoot, $sourceFile.FullName)
        $stagedPath = Join-Path $StagingRoot $relativePath
        New-Item -ItemType Directory -Path (Split-Path -Parent $stagedPath) -Force | Out-Null
        Copy-Item -LiteralPath $sourceFile.FullName -Destination $stagedPath -Force
    }

    $index = [System.IO.File]::ReadAllText((Join-Path $repositoryRoot "README.md"))
    $index = $index.Replace("](Documentation/manual/", "](manual/")
    $index = $index.Replace("](DEVELOPER.md)", "](https://github.com/Kaiju-Solutions/Kaiju-Agents/blob/main/DEVELOPER.md)")
    $index = $index.Replace("](Packages/ca.kaijusolutions.agents/Documentation~/index.md)", "](index.md)")
    [System.IO.File]::WriteAllText((Join-Path $stagedDocumentation "index.md"), $index)
    $stagedLicenseDirectory = Join-Path $stagedDocumentation "license"
    New-Item -ItemType Directory -Path $stagedLicenseDirectory -Force | Out-Null
    $packageLicense = [System.IO.File]::ReadAllText((Join-Path $packageRoot "License.md")).Replace("`r`n", "`n").TrimEnd()
    $packageNotices = [System.IO.File]::ReadAllText((Join-Path $packageRoot "Third-Party Notices.md")).Replace("`r`n", "`n").TrimEnd()
    $repositoryLicensePath = Join-Path $repositoryRoot "LICENSE.md"
    $sourceLicense = [System.IO.File]::ReadAllText($repositoryLicensePath).Replace("`r`n", "`n").TrimEnd()
    $licenseHeader = "# $packageLicense`n`n# Legal`n`n"
    $noticesFooter = "`n`n$packageNotices"
    if (-not $sourceLicense.StartsWith($licenseHeader, [System.StringComparison]::Ordinal) -or
        -not $sourceLicense.EndsWith($noticesFooter, [System.StringComparison]::Ordinal))
    {
        throw "The repository license page must contain the package license, the Legal section, and the package Third-Party Notices in that order."
    }
    Copy-Item -LiteralPath $repositoryLicensePath -Destination (Join-Path $stagedLicenseDirectory "index.md") -Force
}

function Set-DocumentationDefines
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $StagingRoot
    )

    $stagedDocumentation = Join-Path $StagingRoot "Documentation"
    $trueDefines = @(Get-Content -LiteralPath (Join-Path $stagedDocumentation "TRUE.txt") | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    $falseDefines = @(Get-Content -LiteralPath (Join-Path $stagedDocumentation "FALSE.txt") | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    $sourceFiles = Get-ChildItem -LiteralPath (Join-Path $StagingRoot "Packages/ca.kaijusolutions.agents") -Filter "*.cs" -File -Recurse
    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)

    foreach ($sourceFile in $sourceFiles)
    {
        $originalContent = [System.IO.File]::ReadAllText($sourceFile.FullName)
        $updatedContent = $originalContent

        foreach ($define in $trueDefines)
        {
            $pattern = "\b$([System.Text.RegularExpressions.Regex]::Escape($define))\b"
            $updatedContent = $updatedContent -creplace $pattern, "TRUE"
        }

        foreach ($define in $falseDefines)
        {
            $pattern = "\b$([System.Text.RegularExpressions.Regex]::Escape($define))\b"
            $updatedContent = $updatedContent -creplace $pattern, "FALSE"
        }

        if ($updatedContent -cne $originalContent)
        {
            [System.IO.File]::WriteAllText($sourceFile.FullName, $updatedContent, $utf8WithoutBom)
        }
    }
}

function Update-ApiTableOfContents
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $StagedDocumentation
    )

    $tableOfContentsPath = Join-Path $StagedDocumentation "api/toc.yml"
    if (-not (Test-Path -LiteralPath $tableOfContentsPath -PathType Leaf))
    {
        throw "DocFX did not generate '$tableOfContentsPath'."
    }

    $tableOfContents = [System.IO.File]::ReadAllText($tableOfContentsPath)
    $orderPath = Join-Path $StagedDocumentation "toc_order.txt"
    $desiredOrder = @(Get-Content -LiteralPath $orderPath | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    $entries = @($tableOfContents -split "(?m)^(?=- uid:)" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    $sortedEntries = $entries | Sort-Object {
        if ($_ -match "uid:\s*(\S+)")
        {
            $index = [System.Array]::IndexOf($desiredOrder, $matches[1])
            if ($index -ge 0)
            {
                return $index
            }
        }

        return 9999
    }
    $tableOfContents = $sortedEntries -join ""

    $namespaceDirectory = Join-Path $StagedDocumentation "namespaces"
    $namespaceFiles = Get-ChildItem -LiteralPath $namespaceDirectory -Filter "*.txt" -File
    foreach ($namespaceFile in $namespaceFiles)
    {
        $friendlyName = [System.IO.File]::ReadAllText($namespaceFile.FullName).Trim()
        if ([string]::IsNullOrWhiteSpace($friendlyName))
        {
            continue
        }

        $pattern = "(name:\s+)$([System.Text.RegularExpressions.Regex]::Escape($namespaceFile.BaseName))(?!\S)"
        $tableOfContents = $tableOfContents -creplace $pattern, "name: $friendlyName"
    }

    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
    [System.IO.File]::WriteAllText($tableOfContentsPath, $tableOfContents, $utf8WithoutBom)
}

function Clean-SiteHtml
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $SiteRoot
    )

    $htmlFiles = Get-ChildItem -LiteralPath $SiteRoot -Filter "*.html" -File -Recurse
    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
    $linkTitles = @{}
    $overloadTitles = @{}
    $overloadTargets = @{}
    $typeAliases = @{ Int32 = "int"; UInt32 = "uint"; Int64 = "long"; UInt64 = "ulong"; Int16 = "short"; UInt16 = "ushort"; Single = "float"; Double = "double"; Boolean = "bool"; String = "string"; Byte = "byte"; SByte = "sbyte"; Object = "object" }
    $xrefMap = [System.IO.File]::ReadAllText((Join-Path $SiteRoot "xrefmap.yml"))
    foreach ($reference in [regex]::Matches($xrefMap, '(?ms)^- uid: (?<uid>[^\r\n]+)\r?\n(?<body>.*?)(?=^- uid: |\z)'))
    {
        $body = $reference.Groups["body"].Value
        $href = [regex]::Match($body, '(?m)^  href: (.+)$').Groups[1].Value.Trim()
        $name = [regex]::Match($body, '(?m)^  nameWithType: (.+)$').Groups[1].Value.Trim().Trim('"')
        $commentId = [regex]::Match($body, '(?m)^  commentId: (.+)$').Groups[1].Value.Trim()
        if ($href -and $name)
        {
            foreach ($alias in $typeAliases.Keys)
            {
                $name = $name -creplace "\b$alias\b", $typeAliases[$alias]
            }
            if ($commentId.StartsWith("M:", [System.StringComparison]::Ordinal))
            {
                if (-not $name.Contains("("))
                {
                    $name += "()"
                }
                $name += ";"
                $methodUid = $reference.Groups["uid"].Value -replace '\(.*$', ''
                if (-not $overloadTitles.ContainsKey($methodUid))
                {
                    $overloadTitles[$methodUid] = [System.Collections.Generic.List[string]]::new()
                }
                $overloadTitles[$methodUid].Add($name)
            }
            elseif ($commentId.StartsWith("Overload:", [System.StringComparison]::Ordinal))
            {
                $overloadTargets[$commentId.Substring("Overload:".Length)] = $href
            }
            $linkTitles[$href] = $name
        }
    }
    foreach ($methodUid in $overloadTargets.Keys)
    {
        if ($overloadTitles.ContainsKey($methodUid))
        {
            $linkTitles[$overloadTargets[$methodUid]] = $overloadTitles[$methodUid] -join " "
        }
    }

    foreach ($htmlFile in $htmlFiles)
    {
        $content = [System.IO.File]::ReadAllText($htmlFile.FullName)
        $pagePath = [System.IO.Path]::GetRelativePath($SiteRoot, $htmlFile.FullName).Replace("\", "/")
        $pageTitle = [System.Net.WebUtility]::HtmlDecode(([regex]::Match($content, '(?s)<h1\b[^>]*>(.*?)</h1>').Groups[1].Value -replace '<[^>]+>', '')).Trim()
        if ($pageTitle -and -not $linkTitles.ContainsKey($pagePath))
        {
            $linkTitles[$pagePath] = $pageTitle
            foreach ($heading in [regex]::Matches($content, '(?s)<h[1-6]\b[^>]*\bid="(?<id>[^"]+)"[^>]*>(?<text>.*?)</h[1-6]>'))
            {
                $sectionTitle = [System.Net.WebUtility]::HtmlDecode(($heading.Groups["text"].Value -replace '<[^>]+>', '')).Trim()
                $linkTitles["$pagePath#$($heading.Groups['id'].Value)"] = "$pageTitle - $sectionTitle"
            }
        }
    }

    foreach ($htmlFile in $htmlFiles)
    {
        $originalContent = [System.IO.File]::ReadAllText($htmlFile.FullName)
        $updatedContent = $originalContent -creplace "https?://agents\.kaijusolutions\.ca", ""
        $relativeSiteRoot = [System.IO.Path]::GetRelativePath($htmlFile.DirectoryName, $SiteRoot).Replace("\", "/")
        $relativePrefix = if ($relativeSiteRoot -ceq ".") { "." } else { $relativeSiteRoot }
        $rootRelativeAttributePattern = "(?<attribute>\b(?:href|src|action)\s*=\s*[`"'])(?<path>/(?!/)[^`"']*)"
        $updatedContent = [System.Text.RegularExpressions.Regex]::Replace(
            $updatedContent,
            $rootRelativeAttributePattern,
            {
                param($match)

                $rootRelativePath = $match.Groups["path"].Value
                $pathWithoutSuffix = $rootRelativePath -replace "[?#].*$", ""
                if ($pathWithoutSuffix -ceq "/")
                {
                    $rootRelativePath = "/index.html" + $rootRelativePath.Substring(1)
                }
                elseif (-not [System.IO.Path]::HasExtension($pathWithoutSuffix))
                {
                    $suffix = $rootRelativePath.Substring($pathWithoutSuffix.Length)
                    $rootRelativePath = "$pathWithoutSuffix/index.html$suffix"
                }

                return $match.Groups["attribute"].Value + $relativePrefix + $rootRelativePath
            }
        )
        $updatedContent = $updatedContent -creplace "(content\s*=\s*[`"'][^`"']*\burl=)/(?!/)", "`$1$relativePrefix/index.html"
        $updatedContent = $updatedContent -creplace "name=`"`"", ""
        $updatedContent = $updatedContent -creplace "(<a\s+(?!.*\btarget\b=)[^>]*\bhref\s*=\s*[`"']https?://[^>]+?)>", '$1 target="_blank">'
        $updatedContent = $updatedContent -creplace "<h6><strong>Assembly</strong>: cs\.temp\.dll\.dll</h6>", ""
        $updatedContent = $updatedContent -creplace " </title>", "</title>"
        $updatedContent = $updatedContent -creplace "(\r\n|\n|\r)\s+\| ", " | "
        $updatedContent = $updatedContent -creplace "<title>\s*\|\s*", "<title>"
        $updatedContent = [regex]::Replace($updatedContent, '(?s)<a\b(?<attributes>[^>]*)>(?<label>.*?)</a>', {
            param($match)

            $attributes = $match.Groups["attributes"].Value
            if ($attributes -match '\btitle\s*=')
            {
                return $match.Value
            }
            $href = [System.Net.WebUtility]::HtmlDecode([regex]::Match($attributes, '\bhref="([^"]+)"').Groups[1].Value)
            if (-not $href)
            {
                return $match.Value
            }

            $title = $null
            if ($href -notmatch '^(?:[a-z]+:|//)')
            {
                $parts = $href.Split('#', 2)
                $targetPath = if ($parts[0]) { [System.IO.Path]::GetFullPath((Join-Path $htmlFile.DirectoryName $parts[0])) } else { $htmlFile.FullName }
                $key = [System.IO.Path]::GetRelativePath($SiteRoot, $targetPath).Replace("\", "/")
                if ($parts.Length -eq 2)
                {
                    $key += "#$([System.Uri]::UnescapeDataString($parts[1]))"
                }
                $title = $linkTitles[$key]
            }
            if (-not $title)
            {
                $title = [System.Net.WebUtility]::HtmlDecode(($match.Groups["label"].Value -replace '<[^>]+>', '')).Trim()
            }
            if (-not $title)
            {
                return $match.Value
            }
            $encodedTitle = [System.Net.WebUtility]::HtmlEncode($title)
            return "<a$attributes title=`"$encodedTitle`">$($match.Groups['label'].Value)</a>"
        })
        $genericPipePattern = "([\w\s.,-]+)\s*\|\s*([\w\s.,-]+)"
        $updatedContent = [System.Text.RegularExpressions.Regex]::Replace(
            $updatedContent,
            $genericPipePattern,
            {
                param($match)

                $firstPart = $match.Groups[1].Value.Trim()
                $secondPart = $match.Groups[2].Value.Trim()
                if ($firstPart -ceq $secondPart -and -not [string]::IsNullOrWhiteSpace($firstPart))
                {
                    return $firstPart
                }

                return $match.Value
            }
        )

        if ($htmlFile.Name -ceq "toc.html")
        {
            $updatedContent = $updatedContent -creplace "(?m)[ \t]+(?=\r?$)", ""
        }

        if ($updatedContent -cne $originalContent)
        {
            [System.IO.File]::WriteAllText($htmlFile.FullName, $updatedContent, $utf8WithoutBom)
        }
    }
}

function Get-ConceptualMarkdownFiles
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $StagedDocumentation
    )

    foreach ($sourceFile in Get-ChildItem -LiteralPath $StagedDocumentation -Filter "*.md" -File -Recurse)
    {
        $relativePath = [System.IO.Path]::GetRelativePath($StagedDocumentation, $sourceFile.FullName).Replace("\", "/")
        if ($relativePath.StartsWith("api/", [System.StringComparison]::OrdinalIgnoreCase) -or
            $relativePath.StartsWith("namespaces/", [System.StringComparison]::OrdinalIgnoreCase))
        {
            continue
        }

        [pscustomobject]@{
            Source = $sourceFile.FullName
            RelativePath = $relativePath
        }
    }
}

function Export-OfflineTableOfContents
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $StagedDocumentation,

        [Parameter(Mandatory = $true)]
        [string] $SiteRoot
    )

    $rootTableOfContentsPath = Join-Path $StagedDocumentation "toc.yml"
    $manualTableOfContentsPath = Join-Path $StagedDocumentation "manual/toc.yml"
    $apiTableOfContentsPath = Join-Path $StagedDocumentation "api/toc.yml"
    foreach ($requiredPath in @($rootTableOfContentsPath, $manualTableOfContentsPath, $apiTableOfContentsPath))
    {
        if (-not (Test-Path -LiteralPath $requiredPath -PathType Leaf))
        {
            throw "The offline Markdown table of contents could not be generated because '$requiredPath' does not exist."
        }
    }

    $outputLines = [System.Collections.Generic.List[string]]::new()
    $outputLines.Add("- name: Home")
    $outputLines.Add("  href: index.md")
    $rootLines = [System.IO.File]::ReadAllLines($rootTableOfContentsPath)
    for ($rootLineIndex = 0; $rootLineIndex -lt $rootLines.Length; $rootLineIndex++)
    {
        $nameMatch = [System.Text.RegularExpressions.Regex]::Match($rootLines[$rootLineIndex], '^- name:\s*(?<name>.+)$')
        if (-not $nameMatch.Success -or $rootLineIndex + 1 -ge $rootLines.Length)
        {
            throw "The root DocFX table of contents has an unsupported entry at '${rootTableOfContentsPath}:$($rootLineIndex + 1)'."
        }

        $hrefMatch = [System.Text.RegularExpressions.Regex]::Match($rootLines[$rootLineIndex + 1], '^  href:\s*(?<href>.+)$')
        if (-not $hrefMatch.Success)
        {
            throw "The root DocFX table of contents is missing an href after '${rootTableOfContentsPath}:$($rootLineIndex + 1)'."
        }

        $name = $nameMatch.Groups["name"].Value
        $href = $hrefMatch.Groups["href"].Value
        $outputLines.Add("- name: $name")
        if ($href -ceq "manual/")
        {
            $outputLines.Add("  items:")
            foreach ($manualLine in [System.IO.File]::ReadAllLines($manualTableOfContentsPath))
            {
                if ($manualLine -ceq "items:" -or [string]::IsNullOrWhiteSpace($manualLine))
                {
                    continue
                }

                $adjustedManualLine = $manualLine
                $manualHrefMatch = [System.Text.RegularExpressions.Regex]::Match($manualLine, '^(?<indent>\s*)href:\s*(?<href>.+)$')
                if ($manualHrefMatch.Success)
                {
                    $adjustedManualLine = "$($manualHrefMatch.Groups['indent'].Value)href: manual/$($manualHrefMatch.Groups['href'].Value)"
                }

                $outputLines.Add("  $adjustedManualLine")
            }
        }
        elseif ($href -ceq "api/")
        {
            $outputLines.Add("  items:")
            $apiLines = [System.IO.File]::ReadAllLines($apiTableOfContentsPath)
            for ($apiLineIndex = 0; $apiLineIndex -lt $apiLines.Length; $apiLineIndex++)
            {
                $apiLine = $apiLines[$apiLineIndex]
                if ([string]::IsNullOrWhiteSpace($apiLine) -or $apiLine -ceq "### YamlMime:TableOfContent" -or $apiLine -match '^\s*name\.vb:')
                {
                    continue
                }
                if ($apiLine -match '^(?<indent>\s*)items:$')
                {
                    $outputLines.Add("  $apiLine")
                    continue
                }

                $uidMatch = [System.Text.RegularExpressions.Regex]::Match($apiLine, '^(?<indent>\s*)- uid:\s*(?<uid>.+)$')
                if (-not $uidMatch.Success -or $apiLineIndex + 1 -ge $apiLines.Length)
                {
                    throw "The generated API table of contents has an unsupported entry at '${apiTableOfContentsPath}:$($apiLineIndex + 1)'."
                }

                $indent = $uidMatch.Groups["indent"].Value
                $apiNameMatch = [System.Text.RegularExpressions.Regex]::Match($apiLines[$apiLineIndex + 1], "^$([System.Text.RegularExpressions.Regex]::Escape($indent))  name:\s*(?<name>.+)$")
                if (-not $apiNameMatch.Success)
                {
                    throw "The generated API table of contents is missing a name after '${apiTableOfContentsPath}:$($apiLineIndex + 1)'."
                }

                $uid = $uidMatch.Groups["uid"].Value.Trim('"', "'")
                $apiFileName = $uid.Replace('`', '-') + ".md"
                $apiTarget = "api/$apiFileName"
                if (-not (Test-Path -LiteralPath (Join-Path $SiteRoot $apiTarget) -PathType Leaf))
                {
                    throw "The generated API table of contents entry '$uid' does not map to the expected packaged page '$apiTarget'."
                }

                $outputLines.Add("  $indent- name: $($apiNameMatch.Groups['name'].Value)")
                $outputLines.Add("  $indent  href: $apiTarget")
                $apiLineIndex++
            }
        }
        else
        {
            $outputLines.Add("  href: $href")
        }

        $rootLineIndex++
    }

    $tableOfContentsPath = Join-Path $SiteRoot "toc.yaml"
    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
    [System.IO.File]::WriteAllText($tableOfContentsPath, ($outputLines -join "`n"), $utf8WithoutBom)
}

function Export-OfflineMarkdown
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $StagedDocumentation,

        [Parameter(Mandatory = $true)]
        [string] $SiteRoot
    )

    $markdownFiles = [System.Collections.Generic.List[object]]::new()
    $markdownFiles.AddRange(@(Get-ConceptualMarkdownFiles -StagedDocumentation $StagedDocumentation))

    $markdownTargets = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($markdownFile in $markdownFiles)
    {
        $null = $markdownTargets.Add($markdownFile.RelativePath)
    }

    $apiMarkdownFiles = [System.Collections.Generic.List[object]]::new()
    foreach ($apiMarkdownFile in Get-ChildItem -LiteralPath (Join-Path $SiteRoot "api") -Filter "*.md" -File)
    {
        $relativePath = [System.IO.Path]::GetRelativePath($SiteRoot, $apiMarkdownFile.FullName).Replace("\", "/")
        $apiMarkdownFiles.Add([pscustomobject]@{
                RelativePath = $relativePath
            })
        $null = $markdownTargets.Add($relativePath)
    }

    if ($apiMarkdownFiles.Count -lt 2)
    {
        throw "Offline Markdown export found only $($apiMarkdownFiles.Count) generated scripting API Markdown file(s)."
    }

    $siteUrlPattern = @'
https?://agents\.kaijusolutions\.ca(?<path>/[^\s)\]<>'"]*)?
'@.Trim()
    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
    foreach ($markdownFile in $markdownFiles)
    {
        $destinationPath = Join-Path $SiteRoot $markdownFile.RelativePath
        $destinationDirectory = Split-Path -Parent $destinationPath
        New-Item -ItemType Directory -Path $destinationDirectory -Force | Out-Null
        $content = [System.IO.File]::ReadAllText($markdownFile.Source)
        $content = [System.Text.RegularExpressions.Regex]::Replace(
            $content,
            $siteUrlPattern,
            {
                param($match)

                $uri = [System.Uri]::new($match.Value)
                $sitePath = [System.Uri]::UnescapeDataString($uri.AbsolutePath).TrimStart("/")
                if ([string]::IsNullOrWhiteSpace($sitePath))
                {
                    $targetPath = "index.md"
                }
                else
                {
                    $markdownCandidate = if ($sitePath.EndsWith("/", [System.StringComparison]::Ordinal))
                    {
                        "$($sitePath.TrimEnd('/'))/index.md"
                    }
                    elseif ([System.IO.Path]::GetExtension($sitePath) -ceq ".html")
                    {
                        [System.IO.Path]::ChangeExtension($sitePath, ".md").Replace("\", "/")
                    }
                    elseif ([string]::IsNullOrWhiteSpace([System.IO.Path]::GetExtension($sitePath)))
                    {
                        "$sitePath/index.md"
                    }
                    else
                    {
                        ""
                    }

                    if (-not [string]::IsNullOrWhiteSpace($markdownCandidate) -and $markdownTargets.Contains($markdownCandidate))
                    {
                        $targetPath = $markdownCandidate
                    }
                    elseif ([string]::IsNullOrWhiteSpace([System.IO.Path]::GetExtension($sitePath)))
                    {
                        $targetPath = "$sitePath/index.html"
                    }
                    else
                    {
                        $targetPath = $sitePath
                    }
                }

                $absoluteTargetPath = Join-Path $SiteRoot $targetPath
                $relativeTargetPath = [System.IO.Path]::GetRelativePath($destinationDirectory, $absoluteTargetPath).Replace("\", "/")
                return $relativeTargetPath + $uri.Query + $uri.Fragment
            }
        )
        [System.IO.File]::WriteAllText($destinationPath, $content, $utf8WithoutBom)
    }

    Export-OfflineTableOfContents -StagedDocumentation $StagedDocumentation -SiteRoot $SiteRoot

    $linkPatterns = @(
        '(?:!?\[[^\]]*\]\(\s*)(?:<(?<target>[^>]+)>|(?<target>[^\s)]+))',
        '\b(?:href|src)\s*=\s*["''](?<target>[^"'']+)["'']'
    )
    $validationErrors = [System.Collections.Generic.List[string]]::new()
    $validatedLinkCount = 0
    $validationFiles = [System.Collections.Generic.List[object]]::new()
    $validationFiles.AddRange($markdownFiles)
    $validationFiles.AddRange($apiMarkdownFiles)
    foreach ($markdownFile in $validationFiles)
    {
        $destinationPath = Join-Path $SiteRoot $markdownFile.RelativePath
        $lines = [System.IO.File]::ReadAllLines($destinationPath)
        for ($lineIndex = 0; $lineIndex -lt $lines.Length; $lineIndex++)
        {
            foreach ($linkPattern in $linkPatterns)
            {
                foreach ($match in [System.Text.RegularExpressions.Regex]::Matches($lines[$lineIndex], $linkPattern))
                {
                    $target = $match.Groups["target"].Value
                    if ([string]::IsNullOrWhiteSpace($target) -or $target.StartsWith("#", [System.StringComparison]::Ordinal))
                    {
                        continue
                    }

                    $validatedLinkCount++
                    if ($target -match '^https?://agents\.kaijusolutions\.ca(?:/|$)')
                    {
                        $validationErrors.Add("$($markdownFile.RelativePath):$($lineIndex + 1): Internal URL was not converted to an offline target: $target")
                        continue
                    }
                    if ($target -match '^[A-Za-z][A-Za-z0-9+.-]*:' -or $target.StartsWith("//", [System.StringComparison]::Ordinal))
                    {
                        continue
                    }

                    $pathWithoutSuffix = ($target -split '[?#]', 2)[0]
                    if ([string]::IsNullOrWhiteSpace($pathWithoutSuffix))
                    {
                        continue
                    }
                    if ($pathWithoutSuffix.StartsWith("/", [System.StringComparison]::Ordinal))
                    {
                        $validationErrors.Add("$($markdownFile.RelativePath):$($lineIndex + 1): Offline link must be relative: $target")
                        continue
                    }

                    $decodedPath = [System.Uri]::UnescapeDataString($pathWithoutSuffix)
                    $resolvedTarget = [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $destinationPath) $decodedPath))
                    $resolvedSiteRoot = [System.IO.Path]::GetFullPath($SiteRoot).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
                    if (-not $resolvedTarget.StartsWith("$resolvedSiteRoot$([System.IO.Path]::DirectorySeparatorChar)", [System.StringComparison]::OrdinalIgnoreCase))
                    {
                        $validationErrors.Add("$($markdownFile.RelativePath):$($lineIndex + 1): Offline link escapes the documentation root: $target")
                        continue
                    }
                    if (-not (Test-Path -LiteralPath $resolvedTarget -PathType Leaf))
                    {
                        $validationErrors.Add("$($markdownFile.RelativePath):$($lineIndex + 1): Offline link target does not exist: $target")
                        continue
                    }
                    if ([System.IO.Path]::GetExtension($resolvedTarget) -ceq ".html")
                    {
                        $markdownAlternative = [System.IO.Path]::ChangeExtension($resolvedTarget, ".md")
                        if (Test-Path -LiteralPath $markdownAlternative -PathType Leaf)
                        {
                            $validationErrors.Add("$($markdownFile.RelativePath):$($lineIndex + 1): Offline link targets HTML instead of Markdown: $target")
                        }
                    }
                }
            }
        }
    }

    $tableOfContentsPath = Join-Path $SiteRoot "toc.yaml"
    $tableOfContentsLines = [System.IO.File]::ReadAllLines($tableOfContentsPath)
    $tableOfContentsLinkCount = 0
    for ($lineIndex = 0; $lineIndex -lt $tableOfContentsLines.Length; $lineIndex++)
    {
        $hrefMatch = [System.Text.RegularExpressions.Regex]::Match($tableOfContentsLines[$lineIndex], '^\s*href:\s*(?<target>.+?)\s*$')
        if (-not $hrefMatch.Success)
        {
            continue
        }

        $target = $hrefMatch.Groups["target"].Value.Trim('"', "'")
        $tableOfContentsLinkCount++
        if ($target -match '^https?://agents\.kaijusolutions\.ca(?:/|$)')
        {
            $validationErrors.Add("toc.yaml:$($lineIndex + 1): Internal URL was not converted to an offline target: $target")
            continue
        }
        if ($target -match '^[A-Za-z][A-Za-z0-9+.-]*:' -or $target.StartsWith("//", [System.StringComparison]::Ordinal))
        {
            continue
        }
        if ($target.StartsWith("/", [System.StringComparison]::Ordinal))
        {
            $validationErrors.Add("toc.yaml:$($lineIndex + 1): Offline table-of-contents link must be relative: $target")
            continue
        }

        $pathWithoutSuffix = ($target -split '[?#]', 2)[0]
        $decodedPath = [System.Uri]::UnescapeDataString($pathWithoutSuffix)
        $resolvedTarget = [System.IO.Path]::GetFullPath((Join-Path $SiteRoot $decodedPath))
        $resolvedSiteRoot = [System.IO.Path]::GetFullPath($SiteRoot).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
        if (-not $resolvedTarget.StartsWith("$resolvedSiteRoot$([System.IO.Path]::DirectorySeparatorChar)", [System.StringComparison]::OrdinalIgnoreCase))
        {
            $validationErrors.Add("toc.yaml:$($lineIndex + 1): Offline table-of-contents link escapes the documentation root: $target")
            continue
        }
        if (-not (Test-Path -LiteralPath $resolvedTarget -PathType Leaf))
        {
            $validationErrors.Add("toc.yaml:$($lineIndex + 1): Offline table-of-contents target does not exist: $target")
            continue
        }
        if ([System.IO.Path]::GetExtension($resolvedTarget) -ceq ".html")
        {
            $markdownAlternative = [System.IO.Path]::ChangeExtension($resolvedTarget, ".md")
            if (Test-Path -LiteralPath $markdownAlternative -PathType Leaf)
            {
                $validationErrors.Add("toc.yaml:$($lineIndex + 1): Offline table-of-contents link targets HTML instead of Markdown: $target")
            }
        }
    }

    if ($validationErrors.Count -gt 0)
    {
        throw "Offline Markdown validation failed:`n$($validationErrors -join "`n")"
    }
    if ($validationFiles.Count -lt 2 -or $validatedLinkCount -lt 1)
    {
        throw "Offline Markdown export produced an unexpectedly small result ($($validationFiles.Count) files and $validatedLinkCount validated links)."
    }
    if ($tableOfContentsLinkCount -le $validationFiles.Count)
    {
        throw "Offline Markdown table-of-contents export produced an unexpectedly small result ($tableOfContentsLinkCount links)."
    }

    return $validationFiles.Count
}

function Enable-FileProtocolDocumentation
{
    param(
        [Parameter(Mandatory = $true)]
        [string] $SiteRoot
    )

    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
    $docFxScriptPath = Join-Path $SiteRoot "styles/docfx.js"
    $searchIndexPath = Join-Path $SiteRoot "index.json"
    if (-not (Test-Path -LiteralPath $docFxScriptPath -PathType Leaf) -or
        -not (Test-Path -LiteralPath $searchIndexPath -PathType Leaf))
    {
        throw "The DocFX runtime or search index needed for offline documentation was not generated."
    }

    $docFxScript = [System.IO.File]::ReadAllText($docFxScriptPath).Replace("`r`n", "`n")
    $workerBlock = @'
    try {
      var worker = new Worker(relHref + 'styles/search-worker.js');
      if (!worker && !window.worker) {
        localSearch();
      } else {
        webWorkerSearch();
      }
'@.Replace("`r`n", "`n")
    $offlineWorkerBlock = @'
    try {
      if (window.location.protocol === 'file:') {
        localSearch(true);
      } else {
        var worker = new Worker(relHref + 'styles/search-worker.js');
        if (!worker && !window.worker) {
          localSearch();
        } else {
          webWorkerSearch();
        }
      }
'@.Replace("`r`n", "`n")
    if (-not $docFxScript.Contains($workerBlock))
    {
        throw "The pinned DocFX search-worker block changed and could not be adapted for file URLs."
    }

    $docFxScript = $docFxScript.Replace($workerBlock, $offlineWorkerBlock)
    $localSearchBlock = @'
    function localSearch() {
      console.log("using local search");
      var lunrIndex = lunr(function () {
        this.ref('href');
        this.field('title', { boost: 50 });
        this.field('keywords', { boost: 20 });
      });
      lunr.tokenizer.seperator = /[\s\-\.]+/;
      var searchData = {};
      var searchDataRequest = new XMLHttpRequest();

      var indexPath = relHref + "index.json";
      if (indexPath) {
        searchDataRequest.open('GET', indexPath);
        searchDataRequest.onload = function () {
          if (this.status != 200) {
            return;
          }
          searchData = JSON.parse(this.responseText);
          for (var prop in searchData) {
            if (searchData.hasOwnProperty(prop)) {
              lunrIndex.add(searchData[prop]);
            }
          }
        }
        searchDataRequest.send();
      }

      $("body").bind("queryReady", function () {
        var hits = lunrIndex.search(query);
        var results = [];
        hits.forEach(function (hit) {
          var item = searchData[hit.ref];
          results.push({ 'href': item.href, 'title': item.title, 'keywords': item.keywords });
        });
        handleSearchResults(results);
      });
'@.Replace("`r`n", "`n")
    $offlineLocalSearchBlock = @'
    function localSearch(offline) {
      lunr.tokenizer.separator = /[\s\-\.\(\)]+/;
      var lunrIndex;
      var searchData = {};
      var loadingOfflineIndex = false;

      function buildSearchIndex() {
        lunrIndex = lunr(function () {
          this.ref('href');
          this.field('title', { boost: 50 });
          this.field('keywords', { boost: 20 });
          for (var prop in searchData) {
            if (searchData.hasOwnProperty(prop)) {
              this.add(searchData[prop]);
            }
          }
        });
      }

      if (!offline) {
        var searchDataRequest = new XMLHttpRequest();
        var indexPath = relHref + "index.json";
        if (indexPath) {
          searchDataRequest.open('GET', indexPath);
          searchDataRequest.onload = function () {
            if (this.status != 200) {
              return;
            }
            searchData = JSON.parse(this.responseText);
            buildSearchIndex();
            runQuery();
          }
          searchDataRequest.send();
        }
      }

      function loadOfflineIndex() {
        if (loadingOfflineIndex) {
          return;
        }
        loadingOfflineIndex = true;
        var results = $('#search-results>.sr-items');
        results.html('<p role="status">Loading search indexâ€¦</p>');
        var script = document.createElement('script');
        function showError() {
          results.html('<p role="status">Unable to load the offline search index.</p>');
        }
        script.src = relHref + 'styles/offline-search.js';
        script.onload = function () {
          var search = window.kaijuOfflineSearch;
          if (!search) {
            showError();
            return;
          }
          searchData = search.documents;
          lunrIndex = lunr.Index.load(search.index);
          delete window.kaijuOfflineSearch;
          runQuery();
        };
        script.onerror = showError;
        document.head.appendChild(script);
      }

      function runQuery() {
        if (!lunrIndex || !query || query.length < 3) {
          return;
        }
        var hits = lunrIndex.search(query);
        var results = [];
        hits.forEach(function (hit) {
          var item = searchData[hit.ref];
          results.push({ 'href': item.href, 'title': item.title, 'keywords': item.keywords });
        });
        handleSearchResults(results);
      }

      $("body").bind("queryReady", function () {
        if (offline && !lunrIndex) {
          loadOfflineIndex();
          return;
        }
        runQuery();
      });
'@.Replace("`r`n", "`n")
    if (-not $docFxScript.Contains($localSearchBlock))
    {
        throw "The pinned DocFX local-search block changed and could not be adapted for embedded search data."
    }

    $docFxScript = $docFxScript.Replace($localSearchBlock, $offlineLocalSearchBlock)
    $linksCall = "  renderLinks();"
    $offlineLinksCall = "  if (window.location.protocol !== 'file:') {`n    renderLinks();`n  }"
    if (-not $docFxScript.Contains($linksCall))
    {
        throw "The pinned DocFX link-rendering call changed and could not be adapted for file URLs."
    }

    $docFxScript = $docFxScript.Replace($linksCall, $offlineLinksCall)
    $logoCall = "  renderLogo();"
    $offlineLogoCall = "  if (window.location.protocol !== 'file:') {`n    renderLogo();`n  }"
    if (-not $docFxScript.Contains($logoCall))
    {
        throw "The pinned DocFX logo-rendering call changed and could not be adapted for file URLs."
    }

    $docFxScript = $docFxScript.Replace($logoCall, $offlineLogoCall)
    [System.IO.File]::WriteAllText($docFxScriptPath, $docFxScript, $utf8WithoutBom)

    $navigation = [ordered]@{}
    foreach ($tableOfContentsFile in Get-ChildItem -LiteralPath $SiteRoot -Filter "toc.html" -File -Recurse)
    {
        $relativePath = [System.IO.Path]::GetRelativePath($SiteRoot, $tableOfContentsFile.FullName).Replace("\", "/")
        $navigation[$relativePath] = [System.IO.File]::ReadAllText($tableOfContentsFile.FullName)
    }

    if (-not $navigation.Contains("toc.html"))
    {
        throw "The root DocFX navigation file was not generated."
    }

    $navigationJson = ConvertTo-Json -InputObject $navigation -Compress -Depth 5
    Invoke-CheckedNativeCommand `
        -Description "Building the offline search index" `
        -FilePath "node" `
        -ArgumentList @((Join-Path $repositoryRoot "Tools/build_offline_search.cjs"), $SiteRoot)
    $offlineScriptTemplate = @'
(function () {
  if (window.location.protocol !== 'file:') {
    return;
  }

  var navigation = __NAVIGATION_JSON__;
  var relativeRoot = document.querySelector("meta[property='docfx:rel']");
  var relativeRootPath = relativeRoot ? relativeRoot.getAttribute('content') : '';
  var tocReference = document.querySelector("meta[property='docfx:tocrel']");
  var tocReferencePath = tocReference ? tocReference.getAttribute('content') : 'toc.html';
  var rootUrl = new URL(relativeRootPath || './', window.location.href);
  var tocUrl = new URL(tocReferencePath, window.location.href);
  var tocKey = decodeURIComponent(tocUrl.pathname.substring(rootUrl.pathname.length));

  function parseHtml(html) {
    var container = document.createElement('div');
    container.innerHTML = html;
    return container;
  }

  function isExternal(href) {
    return /^(?:[a-z][a-z0-9+.-]*:|\/\/|#)/i.test(href);
  }

  function isCurrentDocument(link) {
    var target = new URL(link.href, window.location.href);
    return target.protocol === window.location.protocol &&
      target.pathname.toLowerCase() === window.location.pathname.toLowerCase();
  }

  var navbar = document.getElementById('navbar');
  var rootNavigation = parseHtml(navigation['toc.html']);
  var navbarList = rootNavigation.querySelector('#toc > ul');
  if (navbar && navbarList) {
    navbarList.classList.add('navbar-nav');
    navbar.appendChild(navbarList);
    var navbarLinks = navbarList.querySelectorAll('a[href]');
    for (var navbarIndex = 0; navbarIndex < navbarLinks.length; navbarIndex++) {
      var navbarLink = navbarLinks[navbarIndex];
      var navbarHref = navbarLink.getAttribute('href');
      if (!isExternal(navbarHref)) {
        navbarLink.setAttribute('href', relativeRootPath + navbarHref);
      }
      if (isCurrentDocument(navbarLink) || navbarLink.getAttribute('name') === tocKey) {
        navbarLink.classList.add('active');
      }
    }
  }

  var sidebar = document.getElementById('sidetoc');
  var sidebarNavigation = navigation[tocKey];
  if (sidebar && sidebarNavigation) {
    var sidebarSource = parseHtml(sidebarNavigation);
    var sidebarContent = sidebarSource.querySelector('#sidetoggle > div');
    if (sidebarContent) {
      sidebar.appendChild(sidebarContent);
      var sidebarLinks = sidebar.querySelectorAll('a[href]');
      for (var sidebarIndex = 0; sidebarIndex < sidebarLinks.length; sidebarIndex++) {
        if (isCurrentDocument(sidebarLinks[sidebarIndex])) {
          sidebarLinks[sidebarIndex].classList.add('active');
        }
      }
    }
  }
})();
'@
    $offlineScript = $offlineScriptTemplate.Replace("__NAVIGATION_JSON__", $navigationJson)
    $offlineScriptPath = Join-Path $SiteRoot "styles/offline.js"
    [System.IO.File]::WriteAllText($offlineScriptPath, $offlineScript, $utf8WithoutBom)

    $injectedPageCount = 0
    foreach ($htmlFile in Get-ChildItem -LiteralPath $SiteRoot -Filter "*.html" -File -Recurse)
    {
        $html = [System.IO.File]::ReadAllText($htmlFile.FullName)
        $relativeStylesPath = [System.IO.Path]::GetRelativePath($htmlFile.DirectoryName, (Join-Path $SiteRoot "styles")).Replace("\", "/")
        $docFxTag = "<script type=`"text/javascript`" src=`"$relativeStylesPath/docfx.js`"></script>"
        $offlineTag = "<script type=`"text/javascript`">if (window.location.protocol === 'file:') { document.write('<script type=`"text/javascript`" src=`"$relativeStylesPath/lunr.min.js`"><\/script><script type=`"text/javascript`" src=`"$relativeStylesPath/offline.js`"><\/script>'); }</script>"
        if (-not $html.Contains($docFxTag))
        {
            continue
        }

        $html = $html.Replace($docFxTag, "$offlineTag`n    $docFxTag")
        [System.IO.File]::WriteAllText($htmlFile.FullName, $html, $utf8WithoutBom)
        $injectedPageCount++
    }

    if ($injectedPageCount -lt 2)
    {
        throw "Offline runtime data was injected into only $injectedPageCount documentation page(s)."
    }
}

if ([string]::IsNullOrWhiteSpace($OutputPath))
{
    $OutputPath = $defaultOutputPath
}
elseif (-not [System.IO.Path]::IsPathRooted($OutputPath))
{
    $OutputPath = Join-Path $repositoryRoot $OutputPath
}

$resolvedOutputPath = [System.IO.Path]::GetFullPath($OutputPath)
$resolvedRepositoryRoot = [System.IO.Path]::GetFullPath($repositoryRoot)
$resolvedPackageRoot = [System.IO.Path]::GetFullPath($packageRoot)
if ([string]::Equals($resolvedOutputPath, $resolvedRepositoryRoot, [System.StringComparison]::OrdinalIgnoreCase) -or
    [string]::Equals($resolvedOutputPath, $resolvedPackageRoot, [System.StringComparison]::OrdinalIgnoreCase))
{
    throw "The documentation output cannot replace the repository or package root."
}

$docFxExecutable = Resolve-DocFx
$stagingRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("Kaiju-Documentation-" + [System.Guid]::NewGuid().ToString("N"))
$stagedDocumentation = Join-Path $stagingRoot "Documentation"
$stagedSite = Join-Path $stagingRoot "_site"

try
{
    New-Item -ItemType Directory -Path $stagingRoot -Force | Out-Null
    Copy-DocumentationInputs -StagingRoot $stagingRoot
    Set-DocumentationDefines -StagingRoot $stagingRoot

    Push-Location $stagingRoot
    try
    {
        Invoke-CheckedNativeCommand `
            -Description "Generating DocFX API metadata" `
            -FilePath $docFxExecutable `
            -ArgumentList @("metadata", "Documentation/docfx.json", "--logLevel", "Warning")

        Update-ApiTableOfContents -StagedDocumentation $stagedDocumentation

        Invoke-CheckedNativeCommand `
            -Description "Generating the DocFX site" `
            -FilePath $docFxExecutable `
            -ArgumentList @("build", "Documentation/docfx.json", "--logLevel", "Warning")

        $missingConceptualPages = [System.Collections.Generic.List[string]]::new()
        foreach ($conceptualMarkdownFile in Get-ConceptualMarkdownFiles -StagedDocumentation $stagedDocumentation)
        {
            $relativeHtmlPath = [System.IO.Path]::ChangeExtension($conceptualMarkdownFile.RelativePath, ".html").Replace("\", "/")
            if (-not (Test-Path -LiteralPath (Join-Path $stagedSite $relativeHtmlPath) -PathType Leaf))
            {
                $missingConceptualPages.Add($conceptualMarkdownFile.RelativePath)
            }
        }
        if ($missingConceptualPages.Count -ne 0)
        {
            throw "DocFX did not publish $($missingConceptualPages.Count) conceptual Markdown page(s):`n$($missingConceptualPages -join "`n")"
        }

        $publishedTestApiPages = @(
            Get-ChildItem -LiteralPath (Join-Path $stagedSite "api") `
                -Filter "KaijuSolutions.Agents.Tests*.html" `
                -File `
                -ErrorAction SilentlyContinue
        )
        if ($publishedTestApiPages.Count -ne 0)
        {
            throw "The public scripting API contains $($publishedTestApiPages.Count) package test page(s). Exclude test namespaces in Documentation/filterConfig.yml."
        }
    }
    finally
    {
        Pop-Location
    }

    Copy-Item -LiteralPath (Join-Path $stagedDocumentation "404.html") -Destination (Join-Path $stagedSite "404.html") -Force
    Clean-SiteHtml -SiteRoot $stagedSite
    Enable-FileProtocolDocumentation -SiteRoot $stagedSite
    $markdownCount = 0
    if (-not $SkipOfflineMarkdown)
    {
        Write-Host "Converting the scripting API to offline Markdown..."
        $htmlAgilityPackPath = Join-Path (Split-Path -Parent $docFxExecutable) "HtmlAgilityPack.dll"
        $apiMarkdownConverter = Join-Path $repositoryRoot "Convert-DocumentationApiToMarkdown.ps1"
        $apiMarkdownCount = & $apiMarkdownConverter -HtmlRoot (Join-Path $stagedSite "api") -HtmlAgilityPackPath $htmlAgilityPackPath
        if ($apiMarkdownCount -lt 2)
        {
            throw "Scripting API conversion produced only $apiMarkdownCount Markdown file(s)."
        }

        Write-Host "Generating offline Markdown documentation..."
        $markdownCount = Export-OfflineMarkdown -StagedDocumentation $stagedDocumentation -SiteRoot $stagedSite
    }
    $manifestPath = Join-Path $stagedSite "manifest.json"
    if (Test-Path -LiteralPath $manifestPath)
    {
        Remove-Item -LiteralPath $manifestPath -Force
    }

    $sitemapPath = Join-Path $stagedSite "sitemap.xml"
    if (Test-Path -LiteralPath $sitemapPath -PathType Leaf)
    {
        $sitemap = [System.IO.File]::ReadAllText($sitemapPath)
        $sitemap = $sitemap -creplace "(?m)^\s*<lastmod>.*</lastmod>\r?\n?", ""
        [System.IO.File]::WriteAllText($sitemapPath, $sitemap, [System.Text.UTF8Encoding]::new($false))
    }

    if (-not (Test-Path -LiteralPath (Join-Path $stagedSite "index.html") -PathType Leaf))
    {
        throw "The DocFX build completed without producing index.html."
    }

    $htmlCount = @(Get-ChildItem -LiteralPath $stagedSite -Filter "*.html" -File -Recurse).Count
    if ($htmlCount -lt 2)
    {
        throw "The DocFX build produced only $htmlCount HTML file(s)."
    }

    if (-not $SkipLinkCheck)
    {
        $python = if ($IsWindows) { "python" } else { "python3" }
        Invoke-CheckedNativeCommand `
            -Description "Validating offline HTML links" `
            -FilePath $python `
            -ArgumentList @((Join-Path $repositoryRoot "Tools/documentation_links.py"), $stagedSite)
    }

    if (Test-Path -LiteralPath $resolvedOutputPath)
    {
        Remove-ExactDirectory -Path $resolvedOutputPath -ForbiddenPath $resolvedRepositoryRoot
    }

    New-Item -ItemType Directory -Path (Split-Path -Parent $resolvedOutputPath) -Force | Out-Null
    Copy-Item -LiteralPath $stagedSite -Destination $resolvedOutputPath -Recurse -Force
    if ($SkipOfflineMarkdown)
    {
        Write-Host "Built $htmlCount HTML files into '$resolvedOutputPath'."
    }
    else
    {
        Write-Host "Built $htmlCount HTML files, $markdownCount Markdown files, and toc.yaml into '$resolvedOutputPath'."
    }
}
finally
{
    if ($KeepTemporaryFiles)
    {
        Write-Host "Kept temporary documentation inputs at '$stagingRoot'."
    }
    elseif (Test-Path -LiteralPath $stagingRoot)
    {
        Remove-ExactDirectory -Path $stagingRoot -ForbiddenPath ([System.IO.Path]::GetTempPath())
    }
}
