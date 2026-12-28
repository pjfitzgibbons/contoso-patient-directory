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

Needs the .NET 10 SDK (pinned in [`global.json`](global.json)) and, for the tests, Docker.
Run everything from the repo root.

Build:

```bash
dotnet build MHC_ASPNetCore.sln
```

The integration tests need a SQL Server. Start a throwaway one with a generated password, and wait
until it accepts connections:

```bash
export SA_PASSWORD="Aa1-$(openssl rand -hex 12)"
docker run -d --name patient-directory-test-db --platform linux/amd64 \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD="$SA_PASSWORD" \
  -p 127.0.0.1:14333:1433 mcr.microsoft.com/mssql/server:2022-latest
until docker logs patient-directory-test-db 2>&1 | grep -q "Recovery is complete"; do sleep 1; done
```

Run the tests in the same shell. They create the `MyHealthTests` database, and delete it before and
after each run:

```bash
export Data__DefaultConnection__ConnectionString="Server=127.0.0.1,14333;Database=MyHealthTests;User Id=sa;Password=$SA_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet test MHC_ASPNetCore.sln
```

Remove the database server when finished:

```bash
docker rm -f patient-directory-test-db
```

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

