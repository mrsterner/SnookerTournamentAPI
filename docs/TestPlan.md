# Test plan: Snooker Tournament API

## 1. Purpose and scope
The purpose is to verify that the Snooker Tournament API fulfils KRAV-01 to KRAV-07: registering and listing players,
registering players for tournaments, listing participants and drawing matches.
Out of scope: the UI and performance.

## 2. Test objects
- PlayersController and TournamentsController: receive HTTP requests and return status codes.
- PlayerService and TournamentService: contain the business logic.

## 3. Test levels
- Unit tests with xUnit and Moq
- Integration tests with WebApplicationFactory and in-memory SQLite
- Acceptance assessment

## 4. Test environment
- .NET 8. xUnit, Moq, SQLite.
- All automated tests run with: ``dotnet test``
- Manual checks use SQL Server on localhost and Swagger.

## 5. Test cases
| ID    | Req     | Level        | Description                                     | Expected                              |
|-------|---------|--------------|-------------------------------------------------|---------------------------------------|
| TC-01 | KRAV-01 | Unit         | create player with a new e-mail                 | Created, saved once                   |
| TC-02 | KRAV-01 | Unit/Integr. | duplicate e-mail, also upper case or spaces     | refused, not saved, HTTP 409          |
| TC-03 | KRAV-02 | Unit/Integr. | get all players, get one, get an unknown id     | list, player, HTTP 404                |
| TC-04 | KRAV-03 | Unit/Integr. | register an existing / an unknown player        | Success / PlayerNotFound, 404         |
| TC-05 | KRAV-04 | Unit/Integr. | register the same player twice                  | second attempt refused, HTTP 409      |
| TC-06 | KRAV-05 | Unit/Integr. | register with 0, 1, 15 / 16, 17 players present | accepted / TournamentFull             |
| TC-07 | KRAV-06 | Unit/Integr. | list participants after registering             | player is in the list                 |
| TC-08 | KRAV-07 | Unit/Integr. | draw with 8, 10, 16 players                     | half as many matches, each player once |
| TC-09 | KRAV-07 | Unit/Integr. | draw with 0, 1, 6, 7 players                    | refused, nothing saved                |
| TC-10 | KRAV-07 | Unit         | draw with 9, 11, 15 players                     | refused, nothing saved                |

## 6. Test data
- New data by each test such as e-mail, player and tournaments. 
- Players are seeded to the test database. 
- The actual starting data of the app is not used.

## 7. Risks
- SQLite is not SQL Server and they behave differently, for example in case sensitivity, so e-mails are normalized.
- An empty e-mail is accepted, because it is not required.
- Drawing twice is possible.

## 8. Acceptance criteria
- All automated tests pass. Each requirement has at least one unit test and one integration test.
- All requirements KRAV-01 to KRAV-07 are approved.
- The application starts and migrates the database.