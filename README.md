# ChessOpenings
A chess openings database app built with ASP.NET Core MVC (C#, .NET, ASP.NET)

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
