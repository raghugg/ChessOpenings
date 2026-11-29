# ChessOpenings
A chess openings database app built with ASP.NET Core MVC (C#, .NET, ASP.NET)

## Features
- Browse openings with pagination and filter by category (Open, Semi-Open, Closed, Semi-Closed, Flank)
- Search by opening name or ECO code, including a quick search box in the navbar
- Opening details with formatted PGN and a copy-to-clipboard button
- Random opening page
- Create, edit, and delete openings (requires login via ASP.NET Core Identity)
- Basic validation for ECO codes and PGN movetext

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- (Optional) the EF Core CLI: `dotnet tool install --global dotnet-ef`

### Running locally
```bash
git clone https://github.com/raghugg/ChessOpenings.git
cd ChessOpenings
dotnet run
```

The SQLite database (`app.db`) is created and migrated automatically on startup and
seeded with a handful of common openings if it is empty.

### Adding a migration
```bash
dotnet ef migrations add <Name> -o Data/Migrations
```
