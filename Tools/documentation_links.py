"""Validate file links and embedded images in the offline edition."""
import argparse
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urlsplit


class Links(HTMLParser):
    def __init__(self):
        super().__init__()
        self.anchors = set()
        self.links = []

    def handle_starttag(self, tag, attrs):
        for key, value in attrs:
            if value and (key == "id" or (tag == "a" and key == "name")):
                self.anchors.add(value)
            if value and key in ("href", "src"):
                self.links.append(value)


OFFLINE = Path(__file__).resolve().parents[1] / "Packages/ca.kaijusolutions.agents/Documentation~"


def check(root=OFFLINE):
    root = root.resolve()
    expected = [
        "index.html", "index.json", "toc.html", "manual/toc.html", "api/toc.html",
        "styles/offline.js", "styles/offline-search.js",
        "license/index.html",
    ]
    if root == OFFLINE:
        expected.extend(("index.md", "toc.yaml", "license/index.md"))
    for name in expected:
        if not (root / name).is_file():
            raise SystemExit(f"Documentation output is missing: {root / name}")
    pages = {}
    for page in root.rglob("*.html"):
        document = Links()
        document.feed(page.read_text(encoding="utf-8-sig"))
        pages[page] = document
    errors = set()
    for page, document in pages.items():
        for value in document.links:
            url = urlsplit(value)
            if url.scheme or url.netloc:
                continue
            target = (page.parent / unquote(url.path)).resolve() if url.path else page
            if not target.is_relative_to(root) or not target.is_file():
                errors.add(f"{page.relative_to(root)}: missing {value}")
            fragment = unquote(url.fragment)
            if target in pages and fragment and fragment.lower() != "top" and fragment not in pages[target].anchors:
                errors.add(f"{page.relative_to(root)}: missing anchor {value}")
    if errors:
        raise SystemExit("\n".join(sorted(errors)))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path, nargs="?", default=OFFLINE)
    check(parser.parse_args().root)
