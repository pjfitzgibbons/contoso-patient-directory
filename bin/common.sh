# Sourced by the scripts in this folder, not run directly.
set -e
cd "$(dirname "$0")/.."

# Prints a command, then runs it. Pass variables unexpanded so no password is shown.
run() { printf '\n$ %s\n' "$1"; eval "$1"; }

# Starts a throwaway SQL Server on 127.0.0.1, removed on exit with its data.
start_sql_server() {
    container=$1
    local port=$2

    run 'export MSSQL_SA_PASSWORD="Aa1-$(openssl rand -hex 12)"'
    run "docker run --rm -d --name $container --platform linux/amd64 -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD -p 127.0.0.1:$port:1433 mcr.microsoft.com/mssql/server:2022-latest"
    # Set only once our container exists, so a name clash never removes another run's database.
    trap 'run "docker rm -f $container"' EXIT
    # docker top fails, and stops the script, if the server died while starting.
    run "until docker logs $container 2>&1 | grep -q 'Recovery is complete'; do docker top $container >/dev/null; sleep 1; done"
}
