# Barcode Print System

Independent barcode label printing system extracted and re-architected from the barcode module of the Sales ERP (tamerrabee2/Sales, branch master).

One shared backend and one SQL Server database serve three clients: Windows Desktop (DevExpress 25.1), Web (ASP.NET Core) and Mobile (scanner/API client).

## Status

- [x] Phase 1: source analysis (docs/Architecture/01-source-analysis.md)
- [x] Phase 2: Domain, Application, Persistence, REST API, SQL Server schema
- [ ] Authentication endpoints (JWT login, users, roles)
- [ ] Desktop (WinForms + DevExpress 25.1)
- [ ] Web (ASP.NET Core, Arabic RTL)
- [ ] Mobile client

## Run the API

1. Run database/scripts/001_create_schema.sql on SQL Server.
2. Configure secrets (never commit them):
   dotnet user-secrets set "ConnectionStrings:Default" "<your connection string>" --project src/Barcode.API
   dotnet user-secrets set "Jwt:Key" "<random key, 32+ chars>" --project src/Barcode.API
3. dotnet run --project src/Barcode.API

## Architecture

Domain <- Application <- Persistence / API. Desktop, Web and Mobile call the API; printing happens on the machine that owns the printer. Clients create print jobs and a desktop print agent prints pending jobs.

## License

Proprietary. All rights reserved (c) 2026 Tamer Rabee. See NOTICE.md.
