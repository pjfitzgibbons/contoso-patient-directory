# Sourced by the scripts in this folder, not run directly.
set -e
cd "$(dirname "$0")/.."

# The Azure SQL database that provision-azure-sql creates and verify-azure-sql checks.
azure_group=rg-patdir-test
azure_server=sql-patdir-test
azure_database=sqldb-patdir-test

# Prints a command, then runs it. Pass variables unexpanded so no password is shown.
run() { printf '\n$ %s\n' "$1"; eval "$1"; }

# Starts a throwaway Azure SQL Database container on 127.0.0.1, removed on exit with its data.
start_azure_sql() {
    container=$1
    local port=$2

    run 'export MSSQL_SA_PASSWORD="Aa1-$(openssl rand -hex 12)"'
    run "docker run --rm -d --name $container -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD -p 127.0.0.1:$port:1433 mcr.microsoft.com/mssql/azure-sql-db-server:latest"
    # Set only once our container exists, so a name clash never removes another run's database.
    trap 'run "docker rm -f $container"' EXIT
    # docker top fails, and stops the script, if the server died while starting.
    run "until docker exec $container bash -c '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"\$MSSQL_SA_PASSWORD\" -C -b -l 5 -Q \"SELECT 1\"' >/dev/null 2>&1; do docker top $container >/dev/null; sleep 1; done"
}
