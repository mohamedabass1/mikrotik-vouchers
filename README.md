# mikrotik-vouchers

Self-hosted ASP.NET Core API to manage MikroTik User Manager plans and vouchers (RouterOS v6).
Current state: **M1 (foundation)**. See [docs/progress.md](docs/progress.md).

> M1 is **written but untested**. Before the first build and test, follow
> [Generate the first migration](#generate-the-first-migration). See also
> [docs/pending-verification.md](docs/pending-verification.md).

Run all commands from the repository root. They are the same in PowerShell and bash unless noted.

## Requirements

- .NET SDK 10.0
- Access to nuget.org for the first restore (the running application needs no internet)

## Restore, build, test

```
dotnet restore
dotnet build
dotnet test
```

## Create the admin account

There is no default account and no setup endpoint. The password (10 to 128 characters) is typed twice and not echoed.

```
dotnet run --project src/Vouchers.Api -- admin create admin
```

Forgotten password (revokes every token):

```
dotnet run --project src/Vouchers.Api -- admin reset-password
```

## Run

Once per machine, create a local HTTPS certificate (`--trust` works on Windows and macOS):

```
dotnet dev-certs https --trust
dotnet run --project src/Vouchers.Api
```

The API listens on `https://localhost:5001` (this machine only). Serving the LAN with its own certificate is task T25.

PowerShell:

```
Invoke-RestMethod https://localhost:5001/health
$login = Invoke-RestMethod https://localhost:5001/api/v1/auth/login -Method Post -ContentType application/json -Body '{"username":"admin","password":"YOUR_PASSWORD"}'
Invoke-RestMethod https://localhost:5001/openapi/v1.json -Headers @{ Authorization = "Bearer $($login.token)" }
```

bash (`-k` only because the development certificate may not be trusted on Linux):

```
curl -k https://localhost:5001/health
curl -k https://localhost:5001/api/v1/auth/login -H 'Content-Type: application/json' -d '{"username":"admin","password":"YOUR_PASSWORD"}'
curl -k https://localhost:5001/openapi/v1.json -H 'Authorization: Bearer YOUR_TOKEN'
```

## Settings

`src/Vouchers.Api/appsettings.json`, or environment variables such as `Data__Path`.

| Key | Default | Meaning |
|---|---|---|
| `Urls` | `https://localhost:5001` | Listen address |
| `Data:Path` | `App_Data` (inside the API project) | Database, encryption keys, backups |
| `Auth:TokenLifetimeHours` | `12` | Token lifetime |
| `Auth:LoginPermitLimit` | `5` | Password attempts per address per minute |

**The data folder is secret.** It holds the database together with the keys that decrypt it.
Back up the whole folder, and restrict it with OS permissions.

## Configure a router

The API **cannot talk to a router yet**: router endpoints arrive in M2, and so does the
`RouterOs:AllowedWriteHosts` setting. What you can prepare now is a **test CHR VM**.

> These RouterOS commands are **unverified**. Run them on the test VM only, never on the live router.

1. Install the User Manager package and connect Hotspot to it: [docs/local-testing.md](docs/local-testing.md).
2. Give the API its own account, restricted to the server's address, and enable API-SSL.
   Replace `SERVER_IP` and `CHOOSE_A_PASSWORD`:

```
/certificate add name=vouchers-api common-name=router days-valid=3650 key-usage=digital-signature,key-encipherment,tls-server
/certificate sign vouchers-api
/ip service set api-ssl certificate=vouchers-api disabled=no address=SERVER_IP/32
/user group add name=vouchers policy=api,read,write
/user add name=vouchers group=vouchers password=CHOOSE_A_PASSWORD address=SERVER_IP/32
```

3. Run experiments E1 to E8 in [docs/routeros.md](docs/routeros.md) and send back the output.

## Generate the first migration

**Required once, before M1 is merged.** The migration now in `src/Vouchers.Api/Data/Migrations` was written by
hand, which the project rules no longer allow. Replace it with a generated one. This is safe only while no
database holds real data, and only while that migration is not on `main`.

PowerShell:

```
dotnet restore
dotnet tool restore
Remove-Item -Recurse src/Vouchers.Api/Data/Migrations
if (Test-Path src/Vouchers.Api/App_Data) { Remove-Item -Recurse src/Vouchers.Api/App_Data }
dotnet ef migrations add InitialCreate --project src/Vouchers.Api --output-dir Data/Migrations
dotnet build
dotnet test
```

bash:

```
dotnet restore
dotnet tool restore
rm -rf src/Vouchers.Api/Data/Migrations src/Vouchers.Api/App_Data
dotnet ef migrations add InitialCreate --project src/Vouchers.Api --output-dir Data/Migrations
dotnet build
dotnet test
```

Then commit the generated files on the milestone branch.
