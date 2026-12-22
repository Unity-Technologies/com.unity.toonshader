#!/bin/bash
# Closes every Unity project under TestProjects with the Unity CLI.
# Usage: close_test_projects.sh [save|discard|force|if-saved]   (default: save)

mode="${1:-save}"
case "$mode" in
  save|discard|force|if-saved) ;;
  *)
    echo "Usage: $0 [save|discard|force|if-saved]" >&2
    exit 1
    ;;
esac

cd "$(dirname "$0")/.." || exit 1

for d in TestProjects/*/; do
  [ -f "$d/ProjectSettings/ProjectVersion.txt" ] || continue
  echo "Closing $d"
  unity close "$(cd "$d" && pwd -W)" "--$mode"
done
