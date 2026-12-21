
| Req     | Result   | Evidence                                                      | Comment                                                                                   |
|---------|----------|---------------------------------------------------------------|-------------------------------------------------------------------------------------------|
| KRAV-01 | Approved | PlayerServiceCreateTests, RegisterTheSameEmailTwiceIsRefused  | A second player with the same e-mail is refused with 409. Upper case and spaces count as the same e-mail. |
| KRAV-02 | Approved | ReadServiceTests, GetAllPlayers, GettingUnknownPlayer         | All players and a single player can be fetched. An unknown id gives 404.                  |
| KRAV-03 | Approved | RegisterPlayerAsync, UnknownPlayerCannotBeRegistered          | Only existing players can be registered. An unknown player is refused.                    |
| KRAV-04 | Approved | ...AlreadyRegistered..., SamePlayerCannotRegisterTwice        | Registering the same player twice is refused with 409 and nothing is saved the second time. |
| KRAV-05 | Approved | TournamentFull, HasRoom, SeventeenthPlayerIsRefused           | The 16th player is accepted and the 17th is refused. I tested 15, 16 and 17 players.      |
| KRAV-06 | Approved | GetPlayersAsync..., RegisteredPlayerShowsUp...                | The participants of a tournament can be listed, and a new player shows up in the list.    |
| KRAV-07 | Approved | TournamentServiceDrawTests, DrawWithEight..., DrawWithSeven... | The draw works with 8 to 16 players and each player is in one match only. It is refused with fewer than 8 players or an odd number. |

All seven requirements are met, since all the automated tests pass. The main
flows was tested by hand in Swagger. Known limitations are that an empty e-mail is accepted and that a tournament can be drawn
twice, but the requirements do not cover that, so it does not change the approval.