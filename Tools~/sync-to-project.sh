#!/usr/bin/env bash
# Copy this repository into a Unity test project's Packages/ folder as an
# embedded package. The repository stays the source of truth; the copy is
# overwritten on every run.
#
# Usage: Tools~/sync-to-project.sh [--pull-metas] <path-to-unity-project>
#        (or set DAB_TEST_PROJECT instead of passing the path)
#
# --pull-metas  copy .meta files that Unity generated in the copy (for files
#               added to the repository without one) back into the repository.
set -euo pipefail

pull_metas=0
if [[ "${1:-}" == "--pull-metas" ]]; then pull_metas=1; shift; fi

project="${1:-${DAB_TEST_PROJECT:-}}"
if [[ -z "$project" ]]; then
  echo "usage: $0 [--pull-metas] <path-to-unity-project>  (or set DAB_TEST_PROJECT)" >&2
  exit 1
fi
if [[ ! -d "$project/Packages" || ! -d "$project/Assets" ]]; then
  echo "not a Unity project: $project" >&2
  exit 1
fi

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
name="$(sed -n 's/^ *"name": *"\([^"]*\)".*/\1/p' "$repo/package.json" | head -n1)"
dest="$project/Packages/$name"

# .meta files that exist only in the copy are protected from deletion (P),
# so GUIDs Unity assigned are not lost between syncs.
rsync -a --delete \
  --exclude='/.git' --exclude='/.scratch' --exclude='/.claude' \
  --exclude='/Tools~' --exclude='*.local.md' --exclude='*.local.md.meta' \
  --filter='P *.meta' \
  "$repo/" "$dest/"

echo "synced $repo -> $dest"

# Report .meta files Unity created in the copy that the repository lacks.
missing=()
while IFS= read -r -d '' meta; do
  rel="${meta#"$dest/"}"
  [[ -e "$repo/${rel%.meta}" && ! -e "$repo/$rel" ]] && missing+=("$rel")
done < <(find "$dest" -name '*.meta' -print0)

if (( ${#missing[@]} )); then
  if (( pull_metas )); then
    for rel in "${missing[@]}"; do cp "$dest/$rel" "$repo/$rel"; echo "pulled $rel"; done
  else
    echo "Unity generated .meta files missing from the repository:"
    printf '  %s\n' "${missing[@]}"
    echo "Run again with --pull-metas to copy them into the repository, then commit them."
  fi
fi
