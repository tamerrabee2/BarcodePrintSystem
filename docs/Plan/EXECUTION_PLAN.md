# Execution plan (owner steps)

You run these steps on your machine. After each step, send me the result (see "What to send back"). I review it and tell you the next step.

Status key: [ ] not done, [x] done.

## Step 1. Get the code and build it

- [ ] 1.1 Install the .NET 8 SDK (`dotnet --version` must print 8.x).
- [ ] 1.2 `git clone https://github.com/tamerrabee2/BarcodePrintSystem.git`
- [ ] 1.3 `cd BarcodePrintSystem`
- [ ] 1.4 `dotnet restore`
- [ ] 1.5 `dotnet build -c Release`
- [ ] 1.6 `dotnet test`

Done when: build shows 0 errors and all tests pass.
Send back: the full error text if any, or the last 10 lines of output if it passed.

## Step 2. Create the database

- [ ] 2.1 Open SSMS and connect to your SQL Server instance.
- [ ] 2.2 Run `database/scripts/001_create_schema.sql`.
- [ ] 2.3 Run: `SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('bp') ORDER BY name;`
- [ ] 2.4 Run: `SELECT * FROM bp.PrinterProfile; SELECT * FROM bp.LabelTemplate;`

Done when: 7 tables exist (Category, LabelTemplate, PrintJob, PrintJobItem, PrinterProfile, Product, Unit) and the two seed rows are present.
Send back: the list of table names and any SQL error text.

## Step 3. Configure secrets (never commit these)

- [ ] 3.1 `dotnet user-secrets init --project src/Barcode.API`
- [ ] 3.2 `dotnet user-secrets set "ConnectionStrings:Default" "<your SQL Server connection string>" --project src/Barcode.API`
- [ ] 3.3 `dotnet user-secrets set "Jwt:Key" "<random string, 32 or more characters>" --project src/Barcode.API`

Done when: `dotnet user-secrets list --project src/Barcode.API` shows both keys.
Send back: only the key names. Do not paste the values.

## Step 4. Run the API

- [ ] 4.1 `dotnet run --project src/Barcode.API --environment Development`
- [ ] 4.2 Open the Swagger page at the URL printed in the console (`/swagger`).
- [ ] 4.3 Call any endpoint without a token.

Done when: Swagger loads and the endpoint returns 401 Unauthorized. That is the expected result until the login endpoint exists.
Send back: the startup log (remove any connection string) and the status code from 4.3.

## Step 5. Load test data

- [ ] 5.1 Insert at least 10 products into `bp.Product`, some with a barcode and some with a NULL barcode.
- [ ] 5.2 Try inserting two products with the same barcode. The second insert must fail.
- [ ] 5.3 Insert one category and one unit and link a product to them.

Done when: the duplicate barcode is rejected and NULL barcodes are accepted more than once.
Send back: the error message from 5.2.

## Step 6. Facts I need for the Desktop app

Send back:

- [ ] 6.1 Visual Studio version (for example 2022 17.x).
- [ ] 6.2 DevExpress version installed (must be 25.1.x) and whether the NuGet feed is configured.
- [ ] 6.3 Barcode printer model, connection type (USB, network, shared), and DPI (203 or 300).
- [ ] 6.4 Label size in mm and the gap between labels.
- [ ] 6.5 Whether you also print on A4 sticker sheets (rows and columns).
- [ ] 6.6 Windows printer name as shown in Windows settings.

## What to send back after each step

1. Step number.
2. What you ran (copy of the commands).
3. Result: success or the exact error text. Screenshots are fine.
4. Anything you changed that is not in this plan.

I will reply with: review of your result, fixes if needed, and the next step.

## Planned next steps (for information, do not start yet)

| Order | Work | Who writes it |
|---|---|---|
| A | Login endpoint, users, roles, audit log | Me, then you test |
| B | Desktop: login, product list, label print with preview | Me, then you build in Visual Studio |
| C | Desktop print agent (GDI and TSPL from your Sales code) | Me, then you test with the real printer |
| D | Web app (Arabic RTL) | Me |
| E | Mobile client for scanning | Me |

## Progress log

Add a line here after each step if you want a record.

| Date | Step | Result | Notes |
|---|---|---|---|
| | | | |
