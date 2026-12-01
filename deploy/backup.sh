#!/usr/bin/env bash
# Nightly backup of the ArchiArk database (cron, see RUNBOOK section G). Keeps 7 days in ~/backups.
# Express Edition cannot create compressed backups, so there is no COMPRESSION option.
set -euo pipefail
umask 077   # the backup holds password hashes and user data

BACKUP_DIR="$HOME/backups"
CONTAINER_DIR="/var/opt/mssql/backup"
FILE="ArchiArk_$(date +%F).bak"

# Created as the container's own user (mssql), otherwise SQL Server cannot write into it
docker exec mssql mkdir -p "$CONTAINER_DIR"

# The SA password is read inside the container from its own environment: never on the host command line or in a sourced file.
# -b makes sqlcmd exit non-zero on a SQL error, so `set -e` stops before a missing file is copied.
docker exec mssql bash -c 'SQLCMDPASSWORD="${MSSQL_SA_PASSWORD:-$SA_PASSWORD}" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -Q "$0"' \
  "BACKUP DATABASE [ArchiArk] TO DISK = N'$CONTAINER_DIR/$FILE' WITH INIT, CHECKSUM"

mkdir -p "$BACKUP_DIR"
docker cp "mssql:$CONTAINER_DIR/$FILE" "$BACKUP_DIR/$FILE"

# Retention: 7 days, in the container and on the host
docker exec mssql find "$CONTAINER_DIR" -name 'ArchiArk_*.bak' -mtime +7 -delete
find "$BACKUP_DIR" -name 'ArchiArk_*.bak' -mtime +7 -delete

echo "$(date -Is) backup ok: $BACKUP_DIR/$FILE"
