# Dhandai Enterprise

ASP.NET Core MVC (.NET 8) application for Product Master and DC Challan management.

## Run
1. Install .NET 8 SDK.
2. Open `DhandaiEnterprise.sln` in Visual Studio 2022, or run:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Open the HTTPS URL shown in the terminal.

SQLite is used by default and `dhandai.db` is created automatically with sample products.

## Use SQL Server
Edit `appsettings.json`: set `DatabaseProvider` to `SqlServer` and update the `SqlServer` connection string. Delete any old SQLite database if it is no longer needed, then run the app. The schema is created automatically for this starter application.

## Important
- Update the From/To company, address, GST and contact values in `appsettings.json`.
- Download DC creates a self-contained printable HTML file. Open it and choose “Save as PDF” in the browser print dialog.
- The E-way summary groups rows by HSN, adds quantity, and calculates `sum(quantity × product rate)`.


## Security and infrastructure
- MVC login uses secure authentication cookies. Initial user: `admin` / `Admin@123` (change before production).
- JWT: POST JSON `{ "userName":"admin", "password":"Admin@123" }` to `/api/auth/token`; send `Authorization: Bearer <token>` to protected API routes.
- CORS origins are configured in `appsettings.json`. Do not use AllowAnyOrigin with credentials.
- Global exception middleware returns JSON for `/api` and an error page for MVC.
- Daily log files are written to `Logs/dhandai-yyyyMMdd.log`.
- `AuditActionFilter` logs controller action execution; `RequestLoggingMiddleware` logs every HTTP request.
- Replace `Jwt:Key` and the initial password before deployment. Existing SQLite databases need deletion/recreation or an EF migration to add the AppUsers table.
