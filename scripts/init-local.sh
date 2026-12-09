#!/usr/bin/env bash
# Creates the git-ignored local settings. Run it after a clone, and again after a pull that adds settings.
#
#   1. .env from .env.example. Each <generate> value gets a new random value.
#      Names in .env.example that .env does not have yet are added; existing values are kept.
#   2. Every appsettings.<Environment>.local.json from its tracked appsettings.<Environment>.local.example.json,
#      with each ${NAME} replaced by the value of NAME in .env. An existing local file is kept, and the
#      script lists the keys of the example that the local file does not have yet.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

generate() {
  # Hex keeps the value safe in connection strings and URLs. The suffix meets the SQL Server password rules.
  echo "Dev-$(openssl rand -hex 12)-A1"
}

touch .env
while IFS= read -r line || [[ -n "$line" ]]; do
  [[ "$line" =~ ^[A-Za-z_][A-Za-z0-9_]*= ]] || continue
  name="${line%%=*}"
  value="${line#*=}"
  grep -q "^${name}=" .env && continue
  [[ "$value" == "<generate>" ]] && value="$(generate)"
  echo "${name}=${value}" >> .env
  echo "Added ${name} to .env"
done < .env.example

set -a
# shellcheck disable=SC1091
source .env
set +a

while IFS= read -r example; do
  target="${example%.example.json}.json"
  if [[ -f "$target" ]]; then
    missing="$(python3 - "$example" "$target" <<'PY' 2>/dev/null || true
import json, sys
def keys(node, prefix=""):
    if isinstance(node, dict):
        for k, v in node.items():
            yield from keys(v, f"{prefix}{k}:")
    else:
        yield prefix.rstrip(":")
example, target = (json.load(open(p)) for p in sys.argv[1:3])
print("\n".join(sorted(set(keys(example)) - set(keys(target)))))
PY
)"
    [[ -n "$missing" ]] && printf 'Kept %s. It has no value yet for:\n%s\n' "$target" "$missing"
    continue
  fi
  content="$(cat "$example")"
  while IFS= read -r name; do
    content="${content//\$\{$name\}/${!name:-}}"
  done < <(grep -o '\${[A-Za-z_][A-Za-z0-9_]*}' "$example" | sort -u | sed 's/^\${//; s/}$//')
  printf '%s\n' "$content" > "$target"
  echo "Created $target"
done < <(find src -name 'appsettings.*.local.example.json' -not -path '*/bin/*' -not -path '*/obj/*')
