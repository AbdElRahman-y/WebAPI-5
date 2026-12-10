# HealthCare.Api
Run:  dotnet restore
      dotnet tool install --global dotnet-ef   (once)
      dotnet ef migrations add Init   (if you ran an older one before: add a new migration instead)
      dotnet ef database update
      dotnet run
(Edit the connection string in appsettings.json if you don't use LocalDB. If you use a newer .NET, change TargetFramework + package versions.)
