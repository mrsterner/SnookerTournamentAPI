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
| ID    | Req      | Description                                     | Expected |
|-------|----------|-------------------------------------------------|----------|
| TC-01 | KRAV-01  | create player with a new e-mail                 | Created, saved once |
| TC-02 | KRAV-01  | duplicate e-mail, also upper case or spaces     | refused, not saved, HTTP 409 |
| TC-03 | KRAV-02  | get all players, get one, get an unknown id     | list, player, HTTP 404 |
| TC-04 | KRAV-03  | register an existing / an unknown player        | Success / PlayerNotFound |
| TC-05 | KRAV-04  | register the same player twice                  | second attempt refused, HTTP 409 |
| TC-06 | KRAV-05  | register with 0, 1, 15 / 16, 17 players present | accepted / TournamentFull |
| TC-07 | KRAV-06  | list participants after registering             | player is in the list |
| TC-08 | KRAV-07  | draw with 8, 10, 16 players                     | half as many matches, each player once |
| TC-09 | KRAV-07  | draw with 0, 1, 6, 7 players                    | refused, nothing saved |
| TC-10 | KRAV-07  | draw with 9, 11, 15 players                     | refused, nothing saved |

## 6. Test data
New data by each test such as e-mail, player and tournaments. Players are seeded to the test database. 
The actual starting data of the app is not used.

## 7. Risks
- SQlite is not SQL Server, there are differences, emails must be normalized for example.
- E-mails can be empty string as its not required.
- Drawing twice is possible.

## 8. Acceptance criteria
All tests pass. Each requirement has at least one Unit Test and Integration Test. The app must start. 