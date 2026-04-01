#!/usr/bin/env bash
set -euo pipefail

DRY_RUN=false
PREFERRED_BROWSER_APP="${BROWSER_APP:-Google Chrome}"
SELECTED_BROWSER_APP=""
USE_DEFAULT_BROWSER=false

URLS=(
  "http://localhost:9200/_cluster/health"
  "http://localhost:5601"
  "http://localhost:3100/ready"
  "http://localhost:3100/loki/api/v1/labels"
  "http://localhost:3000"
)

if [[ "${1:-}" == "--dry-run" ]]; then
  DRY_RUN=true
  shift
fi

if (( $# > 0 )); then
  URLS=("$@")
fi

CANDIDATE_APPS=(
  "$PREFERRED_BROWSER_APP"
  "Google Chrome"
  "Google Chrome Beta"
  "Google Chrome Canary"
  "Chromium"
)

for app in "${CANDIDATE_APPS[@]}"; do
  if open -Ra "$app" >/dev/null 2>&1; then
    SELECTED_BROWSER_APP="$app"
    break
  fi
done

if [[ -z "$SELECTED_BROWSER_APP" ]]; then
  USE_DEFAULT_BROWSER=true
  echo "Warning: No Chrome app found. Falling back to default browser." >&2
fi

for url in "${URLS[@]}"; do
  if [[ "$DRY_RUN" == "true" ]]; then
    if [[ "$USE_DEFAULT_BROWSER" == "true" ]]; then
      echo "open \"$url\""
    else
      echo "open -a \"$SELECTED_BROWSER_APP\" \"$url\""
    fi
  else
    if [[ "$USE_DEFAULT_BROWSER" == "true" ]]; then
      open "$url"
    else
      open -a "$SELECTED_BROWSER_APP" "$url"
    fi
  fi
done

echo "Done: ${#URLS[@]} URL(s) processed."

