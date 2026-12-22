# Snooker Tournament API
Vidareutvecklat startprojekt: krav KRAV-01 till KRAV-07 implementerade med TDD och testade.

## Starta
1. .NET 8 SDK och SQL Server på localhost.
2. `dotnet run --project SnookerTournamentAPI --launch-profile http`
3. Databasen SnookerMatchDb skapas och migreras automatiskt. Swagger: http://localhost:5233/swagger

## Köra testerna
`dotnet test`
Enhetstesterna mockar repositories. Integrationstesterna använder SQLite i minnet och rör inte SnookerMatchDb.

## Dokumentation
`docs/TestPlan.md`, `docs/AcceptanceAssessment.md`, `docs/BugReports.md`
