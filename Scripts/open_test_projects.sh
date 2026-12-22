#!/bin/bash
# Opens every Unity project under TestProjects with the Unity CLI.

cd "$(dirname "$0")/.." || exit 1

for d in TestProjects/*/; do
  [ -f "$d/ProjectSettings/ProjectVersion.txt" ] || continue
  echo "Opening $d"
  unity open "$(cd "$d" && pwd -W)"
done
