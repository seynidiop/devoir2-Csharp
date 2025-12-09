# CSharp MVC - Détails Compte (Ready for VSCode)

This is a minimal ASP.NET Core MVC project (targeting .NET 7 / .NET 6 compatible) prepared to match your homework requirements:

- MVC structure (Models, Views, Controllers).
- **Details** page behaves exactly as requested:
  - When you open the Details page with no parameter, only a small input appears asking for the account number.
  - After entering the account number and clicking **OK**, the page shows the account info, statistics and paginated transaction history.
  - No create / edit / delete UI provided.
- Uses EF Core InMemory to automatically seed 5 accounts each with 15 transactions at app startup.
- Ready to open in VSCode. To run you need .NET SDK (6 or 7) installed.

## How to run

1. Unzip the project folder and open it in VSCode.
2. In terminal run:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Open the URL shown in terminal (usually https://localhost:5001) and go to `/Account/Details`

