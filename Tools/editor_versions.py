"""Resolve current Unity releases for the supported editor lines."""
import argparse
import json
import os
import re
from urllib.request import urlopen


LINES = ("6000.7", "7000.0")


def latest(line):
    if line not in LINES:
        raise ValueError(f"Unsupported Unity release line: {line}")
    url = f"https://services.api.unity.com/unity/editor/release/v1/releases?limit=1&version={line}."
    with urlopen(url, timeout=30) as response:
        releases = json.load(response)["results"]
    if not releases or not re.fullmatch(re.escape(line) + r"\.\d+[abfp]\d+", releases[0]["version"]):
        raise ValueError(f"No current Unity release found for {line}")
    return releases[0]["version"]


def latest_versions():
    return [latest(line) for line in LINES]


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("line", choices=LINES)
    parser.add_argument("--github-env", action="store_true")
    args = parser.parse_args()
    version = latest(args.line)
    print(version)
    if args.github_env:
        with open(os.environ["GITHUB_ENV"], "a", encoding="utf-8") as output:
            print(f"EDITOR_VERSION={version}", file=output)
