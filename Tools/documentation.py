"""Bundle the authored manual with local page and illustration links for offline use."""
import argparse
import html
from pathlib import Path
import re
from string import Template

from api_reference import generate
import markdown

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Documentation"
TARGET = ROOT / "Packages/ca.kaijusolutions.agents/Documentation~"
OFFLINE = SOURCE / "offline"


def navigation(entries, current):
    items = []
    for href, label in entries:
        active = ' class="active"' if href == current else ""
        selected = ' aria-current="page"' if href == current else ""
        items.append(f'<li{active}><a href="{html.escape(href)}"{selected}>{html.escape(label)}</a></li>')
    return "\n".join(items)


def article_navigation(headings):
    return "\n".join(
        f'<li><a href="#{html.escape(heading["id"])}">{html.escape(heading["name"])}</a>'
        + (f'<ul class="nav">{article_navigation(heading["children"])}</ul>' if heading["children"] else "")
        + "</li>"
        for heading in headings
    )


def build(check=False):
    outputs = {}
    pages = generate(TARGET.parent)
    anchors = {name: re.findall(r'<a id="([^"]+)"></a>', body) for name, body in pages.items()}
    titles = []
    for source in sorted((SOURCE / "manual").glob("*.md")):
        body = source.read_text(encoding="utf-8-sig")
        body = re.sub(r"https://agents\.kaijusolutions\.ca/manual/([\w-]+)(?:\.html|\.md)", r"\1.md", body)
        body = body.replace("https://agents.kaijusolutions.ca/img/", "img/")
        def local_api(match):
            path = f"api/{match[1]}.md"
            if path not in pages:
                return match[0]
            fragment = match[2] or ""
            member = next((a for a in sorted(anchors[path], key=len, reverse=True)
                           if fragment == a or fragment.startswith(a + "_")), None)
            return path + ("#" + member if member else "")
        body = re.sub(r"https://agents\.kaijusolutions\.ca/api/([\w.-]+)\.html(?:#([\w.-]+))?", local_api, body)
        pages[source.name] = body
        titles.append((body.splitlines()[0].lstrip("# "), source.name))

    pages["index.md"] = "# Kaiju Agents\n\nOffline manual for Unity 6.7 and Unity 7.\n\n" + "\n".join(
        f"- [{title}]({name})" for title, name in sorted(titles, key=lambda item: item[1] != "getting-started.md")) + "\n"
    pages["index.md"] += "- [Scripting reference](api/index.md)\n"
    template = Template((OFFLINE / "page.html").read_text(encoding="utf-8"))
    manual_sidebar = [(str(Path(name).with_suffix(".html")), title)
                      for title, name in sorted(titles, key=lambda item: item[1] != "getting-started.md")]
    api_sidebar = [("index.html", "Scripting reference")] + [
        (href + ".html", label)
        for label, href in re.findall(r"^- \[([^\]]+)\]\(([^)]+)\.md\)$", pages["api/index.md"], re.M)
    ]
    for name, body in pages.items():
        outputs[name] = body.encode("utf-8")
        renderer = markdown.Markdown(extensions=["fenced_code", "tables", "toc", "sane_lists"])
        article = renderer.convert(body)
        article = re.sub(r'href="([\w./-]+)\.md([#"])', r'href="\1.html\2', article)
        article = article.replace("<table>", '<table class="table table-bordered table-striped">')
        title = html.escape(body.splitlines()[0].lstrip("# "))
        is_api = name.startswith("api/")
        prefix = "../" if is_api else ""
        output_name = Path(name).with_suffix(".html")
        headings = renderer.toc_tokens
        if headings and headings[0]["level"] == 1:
            headings = headings[0]["children"]
        heading_links = article_navigation(headings)
        section = "Scripting API" if is_api else "Manual"
        page = template.substitute(
            title=title, root=prefix, article=article,
            top_navigation=navigation(
                [(prefix + "index.html", "Manual"), (prefix + "api/index.html", "Scripting API")],
                prefix + ("api/index.html" if is_api else "index.html"),
            ),
            section=section,
            sidebar=navigation(api_sidebar if is_api else manual_sidebar, output_name.name),
            headings=heading_links,
            affix_hidden="" if heading_links else " hidden",
        )
        outputs[output_name.as_posix()] = page.encode("utf-8")
    for folder in ("styles", "fonts"):
        for asset in (OFFLINE / folder).iterdir():
            outputs[f"{folder}/{asset.name}"] = asset.read_bytes()
    outputs["styles/main.css"] = (SOURCE / "custom/styles/main.css").read_bytes()
    for asset in (SOURCE / "resources").iterdir():
        outputs[asset.name] = asset.read_bytes()
    for image in (SOURCE / "img").glob("*"):
        outputs[f"img/{image.name}"] = image.read_bytes()
    # The directory is generated exclusively by this builder.
    for path in TARGET.rglob("*") if TARGET.exists() else ():
        if path.is_file() and path.relative_to(TARGET).as_posix() not in outputs:
            if check:
                raise SystemExit(f"Stale generated documentation: {path}")
            path.unlink()
    for name, data in outputs.items():
        path = TARGET / name
        if check:
            existing = path.read_bytes() if path.is_file() else None
            if existing and path.suffix in (".md", ".html", ".js", ".css", ".svg", ".txt"):
                existing = existing.replace(b"\r\n", b"\n")
                data = data.replace(b"\r\n", b"\n")
            if existing != data:
                raise SystemExit(f"Offline documentation differs: {path}")
        else:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true")
    build(parser.parse_args().check)
