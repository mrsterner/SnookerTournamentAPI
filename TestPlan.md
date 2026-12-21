# Test plan: Snooker Tournament API

## 1. Purpose and scope
Snooker Tournament API must fullfil all requirements, KRAV-01 to KRAV-07. 
Register and listing player, register tournaments, drawing matches and list participants.

## 2. Test objects
PlayersController, TournamentsController, PlayerService, TournamentService

## 3. Test levels
- Unit Tests in form of xUnit and Moq
- Integration Tests as WebApplicationFactory, in-memory SQLite
- Acceptance accessment

## 4. Test environment
.NET 8. xUnit, Moq, SQLite

## 5. Test cases
//TODO make tabular

## 6. Test data
New data by each test such as e-mail, player and tournaments. Players are seeded to the test database. 
The actual starting data of the app is not used.

## 7. Risks
- SQlite is not SQL Server, there are differences, emails must be normalized for example.
- E-mails can be empty string as its not required.
- Drawing twice is possible.

## 8. Acceptance criteria
All tests pass. Each requirement has at least one Unit Test and Integration Test. The app must start. 