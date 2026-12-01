#!/usr/bin/env bash
# Pull the newest images and recreate what changed. Run by hand or by the CI deploy key (authorized_keys forced command).
set -euo pipefail
cd "$(dirname "$0")"

docker compose pull
docker compose up -d --remove-orphans
docker image prune -f
