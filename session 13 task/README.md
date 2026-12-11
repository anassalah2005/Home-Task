# SchoolApp (.NET 8 + EF Core + SQLite)

    dotnet tool restore
    dotnet restore
    dotnet ef migrations add InitialCreate
    dotnet build
    dotnet run

Note: `dotnet run` deletes and recreates school.db each time (demo data).
