[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string] $HtmlRoot,

    [Parameter(Mandatory = $true)]
    [string] $HtmlAgilityPackPath
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $HtmlRoot -PathType Container))
{
    throw "The generated scripting API directory does not exist: '$HtmlRoot'."
}
if (-not (Test-Path -LiteralPath $HtmlAgilityPackPath -PathType Leaf))
{
    throw "HtmlAgilityPack was not found beside DocFX: '$HtmlAgilityPackPath'."
}
if ($null -eq ("HtmlAgilityPack.HtmlDocument" -as [type]))
{
    Add-Type -Path $HtmlAgilityPackPath
}

function Get-HtmlAttribute
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node,

        [Parameter(Mandatory = $true)]
        [string] $Name
    )

    $attribute = $Node.Attributes[$Name]
    if ($null -eq $attribute)
    {
        return ""
    }

    return [System.Net.WebUtility]::HtmlDecode($attribute.Value)
}

function Get-MarkdownAnchor
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node
    )

    $id = Get-HtmlAttribute -Node $Node -Name "id"
    if ([string]::IsNullOrWhiteSpace($id))
    {
        return ""
    }

    return "<a id=`"$id`"></a>"
}

function Convert-ApiLinkTarget
{
    param(
        [Parameter(Mandatory = $true)]
        [AllowEmptyString()]
        [string] $Target
    )

    if ([string]::IsNullOrWhiteSpace($Target) -or
        $Target.StartsWith("#", [System.StringComparison]::Ordinal) -or
        $Target.StartsWith("//", [System.StringComparison]::Ordinal) -or
        $Target -match '^[A-Za-z][A-Za-z0-9+.-]*:')
    {
        return $Target
    }

    $suffixIndex = $Target.IndexOfAny([char[]]@('?', '#'))
    $path = if ($suffixIndex -lt 0) { $Target } else { $Target.Substring(0, $suffixIndex) }
    $suffix = if ($suffixIndex -lt 0) { "" } else { $Target.Substring($suffixIndex) }
    if ([System.IO.Path]::GetExtension($path) -ceq ".html")
    {
        return [System.IO.Path]::ChangeExtension($path, ".md").Replace("\", "/") + $suffix
    }

    return $Target
}

function Convert-InlineChildren
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node
    )

    $builder = [System.Text.StringBuilder]::new()
    foreach ($child in $Node.ChildNodes)
    {
        $null = $builder.Append((Convert-InlineNode -Node $child))
    }

    return $builder.ToString()
}

function Convert-InlineNode
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node
    )

    if ($Node.NodeType.ToString() -ceq "Text")
    {
        $text = [System.Net.WebUtility]::HtmlDecode($Node.InnerText).Replace([char]0xA0, ' ')
        $text = [System.Text.RegularExpressions.Regex]::Replace($text, '\s+', ' ')
        return $text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
    }
    if ($Node.NodeType.ToString() -ceq "Comment")
    {
        return ""
    }

    switch ($Node.Name.ToLowerInvariant())
    {
        "a"
        {
            $anchor = Get-MarkdownAnchor -Node $Node
            $href = Convert-ApiLinkTarget -Target (Get-HtmlAttribute -Node $Node -Name "href")
            $label = (Convert-InlineChildren -Node $Node).Trim()
            if ([string]::IsNullOrWhiteSpace($href))
            {
                return $anchor + $label
            }
            if ([string]::IsNullOrWhiteSpace($label))
            {
                $label = $href
            }

            $title = Get-HtmlAttribute -Node $Node -Name "title"
            $titleSuffix = ""
            if (-not [string]::IsNullOrWhiteSpace($title))
            {
                $title = $title.Replace('"', '&quot;').Replace("`r", " ").Replace("`n", " ")
                $titleSuffix = " `"$title`""
            }
            return "$anchor[$label]($href$titleSuffix)"
        }
        "br"
        {
            return "<br>"
        }
        "code"
        {
            $code = [System.Net.WebUtility]::HtmlDecode($Node.InnerText)
            $delimiter = if ($code.Contains([char]96)) { [string]([char]96) * 2 } else { [string][char]96 }
            return "$delimiter$code$delimiter"
        }
        "strong"
        {
            return "**$((Convert-InlineChildren -Node $Node).Trim())**"
        }
        default
        {
            return (Get-MarkdownAnchor -Node $Node) + (Convert-InlineChildren -Node $Node)
        }
    }
}

function Convert-TableToMarkdown
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node
    )

    $rows = @($Node.SelectNodes(".//tr"))
    if ($rows.Count -eq 0)
    {
        return ""
    }

    $output = [System.Collections.Generic.List[string]]::new()
    for ($rowIndex = 0; $rowIndex -lt $rows.Count; $rowIndex++)
    {
        $cells = @($rows[$rowIndex].SelectNodes("./th|./td"))
        if ($cells.Count -eq 0)
        {
            continue
        }

        $values = [System.Collections.Generic.List[string]]::new()
        foreach ($cell in $cells)
        {
            $anchor = Get-MarkdownAnchor -Node $cell
            $value = $anchor + (Convert-InlineChildren -Node $cell).Trim()
            $value = $value.Replace("|", "\|").Replace("`r", "").Replace("`n", "<br>")
            $values.Add($value)
        }

        $output.Add("| " + ($values -join " | ") + " |")
        if ($output.Count -eq 1)
        {
            $output.Add("| " + ((1..$cells.Count | ForEach-Object { "---" }) -join " | ") + " |")
        }
    }

    if ($output.Count -eq 0)
    {
        return ""
    }

    return ($output -join "`n") + "`n`n"
}

function Convert-BlockChildren
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node
    )

    $builder = [System.Text.StringBuilder]::new()
    foreach ($child in $Node.ChildNodes)
    {
        $null = $builder.Append((Convert-BlockNode -Node $child))
    }

    return $builder.ToString()
}

function Convert-BlockNode
{
    param(
        [Parameter(Mandatory = $true)]
        [object] $Node
    )

    if ($Node.NodeType.ToString() -ceq "Text")
    {
        if ([string]::IsNullOrWhiteSpace($Node.InnerText))
        {
            return ""
        }

        return (Convert-InlineNode -Node $Node).Trim() + "`n`n"
    }
    if ($Node.NodeType.ToString() -ceq "Comment")
    {
        return ""
    }

    $name = $Node.Name.ToLowerInvariant()
    if ($name -match '^h(?<level>[1-6])$')
    {
        $anchor = Get-MarkdownAnchor -Node $Node
        $prefix = "#" * [int]$matches["level"]
        $heading = (Convert-InlineChildren -Node $Node).Trim()
        return $(if ([string]::IsNullOrWhiteSpace($anchor)) { "" } else { "$anchor`n`n" }) + "$prefix $heading`n`n"
    }

    switch ($name)
    {
        "a"
        {
            $value = (Convert-InlineNode -Node $Node).Trim()
            if ([string]::IsNullOrWhiteSpace($value))
            {
                return ""
            }

            return "$value`n`n"
        }
        "p"
        {
            $value = (Convert-InlineChildren -Node $Node).Trim()
            if ([string]::IsNullOrWhiteSpace($value))
            {
                return ""
            }

            return "$value`n`n"
        }
        "pre"
        {
            $codeNode = $Node.SelectSingleNode("./code")
            $code = if ($null -eq $codeNode) { $Node.InnerText } else { $codeNode.InnerText }
            $code = [System.Net.WebUtility]::HtmlDecode($code).TrimEnd("`r", "`n")
            $language = ""
            if ($null -ne $codeNode -and (Get-HtmlAttribute -Node $codeNode -Name "class") -match '(?:^|\s)lang-(?<language>[A-Za-z0-9_+-]+)')
            {
                $language = $matches["language"]
            }
            $tripleFence = [string]([char]96) * 3
            $fence = if ($code.Contains($tripleFence)) { [string]([char]96) * 4 } else { $tripleFence }
            return "$fence$language`n$code`n$fence`n`n"
        }
        "table"
        {
            return Convert-TableToMarkdown -Node $Node
        }
        default
        {
            return Convert-BlockChildren -Node $Node
        }
    }
}

$htmlFiles = @(Get-ChildItem -LiteralPath $HtmlRoot -Filter "*.html" -File | Where-Object { $_.Name -cne "toc.html" } | Sort-Object Name)
if ($htmlFiles.Count -lt 2)
{
    throw "The generated scripting API contains only $($htmlFiles.Count) HTML file(s)."
}

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
$generatedFiles = [System.Collections.Generic.List[string]]::new()
foreach ($htmlFile in $htmlFiles)
{
    $document = [HtmlAgilityPack.HtmlDocument]::new()
    $document.OptionFixNestedTags = $true
    $document.Load($htmlFile.FullName)
    $article = $document.DocumentNode.SelectSingleNode("//article[@id='_content']")
    if ($null -eq $article)
    {
        throw "The generated API page '$($htmlFile.Name)' does not contain the expected DocFX article."
    }

    $markdown = Convert-BlockChildren -Node $article
    $markdown = $markdown.Replace("`r`n", "`n").Replace("`r", "`n")
    $markdown = [System.Text.RegularExpressions.Regex]::Replace($markdown, '[ \t]+\n', "`n")
    $markdown = [System.Text.RegularExpressions.Regex]::Replace($markdown, '\n{3,}', "`n`n").Trim()
    if (-not $markdown.StartsWith("# ", [System.StringComparison]::Ordinal) -and -not $markdown.Contains("`n# "))
    {
        throw "The generated API page '$($htmlFile.Name)' did not produce a top-level Markdown heading."
    }

    foreach ($sourceWithId in $article.SelectNodes(".//*[@id]"))
    {
        $sourceId = Get-HtmlAttribute -Node $sourceWithId -Name "id"
        if (-not [string]::IsNullOrWhiteSpace($sourceId) -and -not $markdown.Contains("<a id=`"$sourceId`"></a>"))
        {
            throw "The generated API Markdown for '$($htmlFile.Name)' lost anchor '$sourceId'."
        }
    }

    $markdownPath = [System.IO.Path]::ChangeExtension($htmlFile.FullName, ".md")
    [System.IO.File]::WriteAllText($markdownPath, $markdown, $utf8WithoutBom)
    $generatedFiles.Add($markdownPath)
}

$targetContentCache = [System.Collections.Generic.Dictionary[string, string]]::new([System.StringComparer]::OrdinalIgnoreCase)
foreach ($markdownPath in $generatedFiles)
{
    $content = [System.IO.File]::ReadAllText($markdownPath)
    $targetContentCache[$markdownPath] = $content
    foreach ($match in [System.Text.RegularExpressions.Regex]::Matches($content, '\]\((?<target>[^\s)]+)\)'))
    {
        $target = $match.Groups["target"].Value
        $resolvedTarget = ""
        if ($target.StartsWith("#", [System.StringComparison]::Ordinal))
        {
            $resolvedTarget = $markdownPath
        }
        elseif ($target.StartsWith("//", [System.StringComparison]::Ordinal) -or
            $target -match '^[A-Za-z][A-Za-z0-9+.-]*:')
        {
            continue
        }
        else
        {
            $pathWithoutSuffix = ($target -split '[?#]', 2)[0]
            if ([System.IO.Path]::GetExtension($pathWithoutSuffix) -ceq ".html")
            {
                throw "Generated API Markdown retained an internal HTML link in '$markdownPath': $target"
            }
            if ([System.IO.Path]::GetExtension($pathWithoutSuffix) -cne ".md" -or $pathWithoutSuffix.StartsWith("../", [System.StringComparison]::Ordinal))
            {
                continue
            }

            $resolvedTarget = [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $markdownPath) ([System.Uri]::UnescapeDataString($pathWithoutSuffix))))
        }
        if (-not (Test-Path -LiteralPath $resolvedTarget -PathType Leaf))
        {
            throw "Generated API Markdown contains a missing API target in '$markdownPath': $target"
        }

        $fragmentIndex = $target.IndexOf('#')
        if ($fragmentIndex -lt 0)
        {
            continue
        }

        $fragment = [System.Uri]::UnescapeDataString($target.Substring($fragmentIndex + 1))
        if ([string]::IsNullOrWhiteSpace($fragment))
        {
            continue
        }
        $targetContent = ""
        if (-not $targetContentCache.TryGetValue($resolvedTarget, [ref]$targetContent))
        {
            $targetContent = [System.IO.File]::ReadAllText($resolvedTarget)
            $targetContentCache[$resolvedTarget] = $targetContent
        }
        if (-not $targetContent.Contains("<a id=`"$fragment`"></a>"))
        {
            throw "Generated API Markdown contains a missing API anchor in '$markdownPath': $target"
        }
    }
}

return $generatedFiles.Count