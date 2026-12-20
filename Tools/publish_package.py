"""Publish a validated source commit as an immutable package-root tag and release branch."""
import json
import os
from pathlib import Path
import re
import subprocess


def git(*args, **kwargs):
    return subprocess.run(["git", *args], text=True, check=True, capture_output=True, **kwargs).stdout.strip()


def publish(source, remote="origin", source_tag=None):
    source = git("rev-parse", "--verify", f"{source}^{{commit}}")
    package = "Packages/ca.kaijusolutions.agents"
    descriptor = json.loads(git("show", f"{source}:{package}/package.json"))
    version = descriptor["version"]
    if not re.fullmatch(r"[0-9]+\.[0-9]+\.[0-9]+(?:-[0-9A-Za-z.-]+)?", version):
        raise ValueError(f"Invalid package version {version}")
    if source_tag is not None and source_tag != version:
        raise ValueError(f"Source tag {source_tag} does not match package version {version}")
    tree = git("rev-parse", f"{source}:{package}")
    tag = "refs/tags/" + version
    branch = "refs/heads/release"
    existing = git("ls-remote", "--refs", remote, tag)
    lease = []
    if existing:
        expected = existing.split()[0]
        git("fetch", "--no-tags", remote, tag)
        if git("rev-parse", "FETCH_HEAD") != expected:
            raise ValueError(f"Tag {version} changed while fetching")
        if git("rev-parse", "FETCH_HEAD^{tree}") == tree:
            return version
        if source_tag is None or git("rev-parse", "FETCH_HEAD^{commit}") != source:
            raise ValueError(f"Published version {version} has different package contents")
        # Only promote the triggering project tag, never overwrite another release.
        lease = [f"--force-with-lease={tag}:{expected}"]
    elif source_tag is not None:
        raise ValueError(f"Source tag {version} no longer exists")
    parent = git("ls-remote", "--refs", remote, branch)
    parents = []
    if parent:
        git("fetch", "--no-tags", remote, branch)
        parents = ["-p", git("rev-parse", "FETCH_HEAD")]
    commit = git("-c", "user.name=Kaiju package release", "-c", "user.email=release@users.noreply.github.com",
                 "commit-tree", tree, *parents, "-m", f"Kaiju Agents {version} from {source}")
    git("push", "--atomic", *lease, remote, f"{commit}:{branch}", f"{commit}:{tag}")
    return version


if __name__ == "__main__":
    source_tag = os.environ["GITHUB_REF_NAME"] if os.environ.get("GITHUB_REF_TYPE") == "tag" else None
    version = publish(os.environ["GITHUB_SHA"], source_tag=source_tag)
    url = f"{os.environ['GITHUB_SERVER_URL']}/{os.environ['GITHUB_REPOSITORY']}.git#{version}"
    with Path(os.environ["GITHUB_OUTPUT"]).open("a") as output:
        print(f"version={version}\nurl={url}", file=output)
