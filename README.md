# Contoso Health Partners — patient directory

> [!CAUTION]
> **Intentionally insecure. Teaching artifact. Do not deploy.**
>
> This app's authentication is broken on purpose, so that later parts of the series can find and
> fix it. Synthetic data only; it has never held real patient information and must not.
>
> | Deliberate weakness | Removed in |
> |---|---|
> | Local `AspNetUsers` table with its own password hashes, separate from every other app | Act 5.5 |
> | `/api/v1/` REST API authenticated by HTTP Basic against the same `AspNetUsers` table: a real user's password on every request, landing in request logs, with no expiry or revocation | Act 5.5 |
> | No multi-factor authentication | Act 5.7 |
> | The app signs in to Azure SQL as the server admin, with a password in its connection string | Act 7.1 |
> | Audit is `Created`/`LastModified` stamps on the row; no history of who changed what | Act 6.1 |
>
> Contoso Health Partners is fictional. The code is Microsoft's archived HealthClinic.biz demo,
> [`microsoft/myhealthclinic2017`](https://github.com/microsoft/myhealthclinic2017), used under
> the MIT License (see [`LICENSE`](LICENSE)). This project is not affiliated with or endorsed by
> Microsoft.

"The Rolodex": the oldest of three legacy apps at a fictional healthcare company, a ~2016
C# / ASP.NET Core / EF Core / SQL Server patient directory with a REST API bolted on around 2019.

Part of the Contoso Health Partners teaching series; the roadmap is `PLAN.md` in
[`ms-security-docs`](https://github.com/pjfitzgibbons/ms-security-docs).

## Build and test

Needs the .NET 10 SDK (pinned in [`global.json`](global.json)), Node.js 22 for the front end and,
to run the app or the tests, Docker. Run everything from the repo root.

```bash
bin/build   # front end, then the solution
bin/run     # bin/build, then the app on http://localhost:5080
bin/test    # the integration tests
```

Each prints its commands before running them. `bin/run` and `bin/test` start a throwaway
[Azure SQL Database container](https://learn.microsoft.com/azure/azure-sql/database/azure-sql-database-container-quickstart?view=azuresql#what-is-the-azure-sql-database-container)
(public preview) and remove it, with its data, on exit. The tests create and delete the
`MyHealthTests` database.

`appsettings.json` holds no connection string. The scripts pass it in an environment variable; to
run the app against another Azure SQL database, set `ConnectionStrings__DefaultConnection`, or
`ConnectionStrings:DefaultConnection` in user-secrets. On start the app applies any pending EF Core
migrations, and a database never seeded gets one tenant with its doctors and patients, plus the `User` and `Admin` logins from
[`appsettings.json`](src/MyHealth.Web/appsettings.json). A `SeedMarkers` row, written in the same
transaction as the seed, records that it ran, so deleting users or tenants never re-seeds.

A database created by an earlier build with `EnsureCreatedAsync` has no migration history, so the
app fails on start trying to create tables that exist. Drop the database and let the app recreate
it. That deletes all its data; there is no in-place upgrade.

After changing the model, add a migration:

```bash
bin/build
dotnet tool restore
dotnet ef migrations add <Name> --project src/MyHealth.Data --startup-project src/MyHealth.Web
```

### Azure SQL Database

Needs `az login`, `sqlcmd` (Go) and the `rg-patdir-test` resource group.

```bash
bin/provision-azure-sql                                                 # create, then migrate
dotnet run --project src/MyHealth.Web -- --urls http://localhost:5080   # first start seeds the data
bin/verify-azure-sql                                                    # settings, schema, row counts
```

| Setting | Value |
|---|---|
| Cost | None. The [free offer](https://learn.microsoft.com/azure/azure-sql/database/free-tier?view=azuresql) with `AutoPause`: when the monthly grant runs out the database stops until the next month instead of billing. |
| TLS | [Minimum version 1.2](https://learn.microsoft.com/azure/azure-sql/database/connectivity-settings?view=azuresql#minimum-tls-version). |
| Firewall | The IP address that ran `bin/provision-azure-sql`, and nothing else. Run it again after the address changes. The [Allow Azure services](https://learn.microsoft.com/azure/azure-sql/database/firewall-configure?view=azuresql#connections-from-inside-azure) rule is left out because it admits other customers' subscriptions too. |

The server accepts two kinds of sign-in:

| | The app | Migrations and `bin/verify-azure-sql` |
|---|---|---|
| Identity | `patdiradmin`, the server's SQL admin login | The Entra user from `az login`, set as the server's Entra admin |
| Connection string | `User Id=patdiradmin;Password=…` | [`Authentication=Active Directory Default`](https://learn.microsoft.com/sql/connect/ado-net/sql/azure-active-directory-authentication?view=sql-server-ver17#use-default-authentication) |
| Secret to leak | The password, kept in user-secrets on the developer's machine | None: a short-lived token |

The first connection after the database has paused takes about a minute. To remove the server, its
database and its firewall rule:

```bash
az sql server delete -g rg-patdir-test -n sql-patdir-test
```

### Front end

The AngularJS 1.4 UI is built from `src/MyHealth.Web/content/` and the client libraries pinned in
[`package.json`](src/MyHealth.Web/package.json) into `src/MyHealth.Web/wwwroot/`, which is not
committed:

```bash
npm ci --prefix src/MyHealth.Web
npm run build --prefix src/MyHealth.Web
```

`bin/build` runs both. Run `npm run build` again after changing anything under `content/`.
`dotnet publish` runs them itself.

`angularjs-toaster` 0.4.18 is not on npm, so its script is vendored in
`src/MyHealth.Web/content/vendor/`.

## Upstream README

The original README of [`microsoft/myhealthclinic2017`](https://github.com/microsoft/myhealthclinic2017), kept as imported.

### My Health Clinic
![](mhc-dashboard.png)

### Overview
My Health Clinic, a sample application built for demo and training purposes, is for a fictious health care provider **HealthClinic.biz**. 
HealthClinic.biz uses different Microsoft and multi-channel apps built with Visual Studio and Azure to grow their business and modernize their customer experience. 
They also innovate and offer multiple apps and services—including websites, mobile apps, and wearable apps—to empower their patient’s well-being with easy access to manage their healthcare data and stay healthy.

**Note:** The code has been modified from the original version. The mobile (Xamarin and Cordova) projects have been removed and the web project has been upgraded to work in Visual Studio 2017.      
You can find the old, original code on this [GitHub repo](https://github.com/Microsoft/HealthClinic.biz)

### Prerequisites
* Visual Studio 2017 
* Bower extension for Visual Studio Team Services 
* An active Azure subscription 

### Blogs posts

Here's links to blog posts related to this project:

[Connect(“demos”);](http://blogs.msdn.com/b/visualstudio/archive/2015/12/08/connect-demos-2015-healthclinic-biz.aspx) // 2015: HealthClinic.biz by Erika Ehrli
[ASP.NET 5 and .NET Core RC1 in context Plus all the Connect 2015]http://www.hanselman.com/blog/ASPNET5AndNETCoreRC1InContextPlusAllTheConnect2015News.aspx News by Scott Hanselman

### Licenses

This project uses some third-party assets with a license that requires attribution:

Roboto Font: by [Christian Robertson](https://plus.google.com/110879635926653430880/about) ([Roboto at Google Fonts](https://fonts.google.com/specimen/Roboto))
Raleway Font: by Matt McInerney, Pablo Impallari, Rodrigo Fuenzalida and by Igino Marini ([Raleway at Google Fonts](https://www.google.com/fonts/specimen/Raleway))
For additional information about the licenses, please see the dependency repositories.

