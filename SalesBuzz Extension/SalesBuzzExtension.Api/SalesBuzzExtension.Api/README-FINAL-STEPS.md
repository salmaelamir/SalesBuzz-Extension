# SalesBuzz Extension — final run steps

## 1) Database

1. Open `SDK_Minimal_Schema.sql` in SQL Server Management Studio.
2. Change `USE [YourDatabase]` to your real database name (the project defaults to `SalesBuzzDb`).
3. Run the whole script.
4. The script creates the SalesBuzz shared security tables and seeds:
   - BU: `C100`
   - roles: `user`, `admin`
   - demo user: `demo` / `demo123`
   - admin user: `admin` / `admin123`
   - `products` permissions for both roles
   - BU control for `HH_Item`

## 2) Backend

Open a terminal in `SalesBuzzExtension.Api/SalesBuzzExtension.Api`:

```bash
dotnet restore --configfile NuGet.config
dotnet run
```

The HTTP profile is `http://localhost:5279`.

If your SQL Server is not local Windows authentication, update `ConnectionStrings:DefaultConnection` in `appsettings.json`.

## 3) Frontend

Open a second terminal in:

`salesbuzz-extension`

Run:

```bash
npm ci
npm start
```

The frontend normally opens at `http://localhost:4200`.

The frontend API base URL is in `src/app/api-config.ts`:

```ts
export const API_BASE_URL = 'http://localhost:5279/api';
```

Change it only if your backend uses another port.

## 4) Test

1. Open the frontend.
2. Login with `admin` / `admin123`.
3. Open Products.
4. Add, edit, and delete an item.
5. Logout.
6. Login with `demo` / `demo123` and verify the same `products` permissions work.
7. Test Signup with a new `user` account.

## Architecture

- `AppDbContext` derives from `SalesBuzzDbContextBase` and is registered with the SalesBuzz SDK.
- `ApplicationDbContext` maps the extension's user/signup data and `HH_Item` product data.
- Permissions are enforced with the SDK `[HasPermission]` attribute and `HH_SA_RolePermissions`.
- The Products screen uses the supplied `salesbuzz-public-sdk` / `bi-modules` `BI-Grid` and `BI-Nav` components.
