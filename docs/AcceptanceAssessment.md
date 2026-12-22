
| Req     | Result   | Evidence                                                   | Comment                                                                                                                   |
|---------|----------|------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------|
| KRAV-01 | Approved | PlayerServiceCreateTests, RegisterTheSameEmailTwiceIsRefused | A second player with the same e-mail is refused with 409.                                                                 |
| KRAV-02 | Approved | ReadServiceTests, GetAllPlayers, GettingUnknownPlayer      | All players can be fetched. An unknown id gives 404.                                                                      |
| KRAV-03 | Approved | TournamentServiceRegistrationTests, UnknownPlayerCannotBeRegistered       | Only existing players can be registered. An unknown player is refused.                                                    |
| KRAV-04 | Approved | RegisterPlayerAsync_PlayerIsAlreadyRegistered_ReturnsRegisteredAndDontSave, SamePlayerCannotRegisterTwice     | Registering the same player twice is refused and nothing is saved.                                                        |
| KRAV-05 | Approved | TournamentFull, RegisterPlayerAsync_TournamentHasNoRoom_ReturnsTournamentFull, SeventeenthPlayerIsRefused        | The 16th player is accepted and the 17th is refused.                                                                      |
| KRAV-06 | Approved | GetPlayersAsync_ReturnsTheTournamentParticipants, RegisteredPlayerShowsUpInTournamentPlayerList             | The participants of a tournament can be listed, and a new player shows up in the list.                                    |
| KRAV-07 | Approved | TournamentServiceDrawTests, DrawWithEightPlayersCreatesFourSavedMatches, DrawWithSevenPlayersIsRefusedDontSave | The draw works with 8 to 16 players and each player is in one match only. Fewer than 8 players or odd players is refused. |

All seven requirements are met, since all the automated tests pass. The main
flows was tested by hand in Swagger. Known limitations are that an empty e-mail is accepted and that a tournament can be drawn
twice, but the requirements do not cover that, so it does not change the approval.