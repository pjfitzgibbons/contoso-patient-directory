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
> Contoso Health Partners is fictional. This project is not affiliated with or endorsed by
> Microsoft.

"The Rolodex": the oldest of three legacy apps at a fictional healthcare company, a ~2016
C# / ASP.NET Core / EF Core / SQL Server patient directory with a REST API bolted on around 2019.

Part of the Contoso Health Partners teaching series; the roadmap is `PLAN.md` in
[`ms-security-docs`](https://github.com/pjfitzgibbons/ms-security-docs).
