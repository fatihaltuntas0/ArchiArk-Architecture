#!/usr/bin/env bash
# Nightly backup of the ArchiArk database (cron, see RUNBOOK section G). Keeps 7 days in ~/backups.
set -euo pipefail

BACKUP_DIR="$HOME/backups"
CONTAINER_DIR="/var/opt/mssql/backup"
FILE="ArchiArk_$(date +%F).bak"

# SA password from the infra stack (variable name: see RUNBOOK section D-3)
set -a; source "$HOME/infra/.env"; set +a

docker exec -u root mssql mkdir -p "$CONTAINER_DIR"
docker exec mssql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C \
  -Q "BACKUP DATABASE [ArchiArk] TO DISK = N'$CONTAINER_DIR/$FILE' WITH COMPRESSION, INIT, CHECKSUM"

mkdir -p "$BACKUP_DIR"
docker cp "mssql:$CONTAINER_DIR/$FILE" "$BACKUP_DIR/$FILE"

# Retention: 7 days, in the container and on the host
docker exec -u root mssql find "$CONTAINER_DIR" -name 'ArchiArk_*.bak' -mtime +7 -delete
find "$BACKUP_DIR" -name 'ArchiArk_*.bak' -mtime +7 -delete

echo "$(date -Is) backup ok: $BACKUP_DIR/$FILE"
