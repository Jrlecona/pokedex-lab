#!/usr/bin/env bash

set -euo pipefail

readonly timeout_seconds="${1:-120}"

wait_for_url() {
  local name="$1"
  local url="$2"
  local deadline=$((SECONDS + timeout_seconds))

  until curl --fail --silent --show-error --output /dev/null "$url"; do
    if ((SECONDS >= deadline)); then
      echo "Timed out waiting for ${name} at ${url}." >&2
      return 1
    fi

    sleep 2
  done

  echo "${name} is ready."
}

wait_for_url "backend health" "http://localhost:8080/health"
wait_for_url "frontend health" "http://localhost:3000/frontend-health"

curl --fail --silent --show-error --output /dev/null "http://localhost:3000/"
curl --fail --silent --show-error --output /dev/null "http://localhost:3000/favorites"
curl --fail --silent --show-error --output /dev/null "http://localhost:3000/api/favorites"
curl --fail --silent --show-error --output /dev/null "http://localhost:8080/swagger/index.html"
curl --fail --silent --show-error --output /dev/null "http://localhost:8080/openapi/v1.json"

echo "Container smoke tests passed."
