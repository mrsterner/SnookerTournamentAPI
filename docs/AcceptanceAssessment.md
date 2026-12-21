

| Req | Result | Evidence                                                    | Comment |
|-----|--------|-------------------------------------------------------------|---------|
|KRAV-01|Approved| PlayerServiceCreateTests,RegisterTheSameEmailTwiceIsRefused |duplicates refused with 409|
|KRAV-02|Approved| ReadServiceTests, GetAllPlayers, GettingUnknownPlayer       ||
|KRAV-03|Approved| RegisterPlayerAsync, UnknownPlayerCannotBeRegistered        |only existing players can be registered|
|KRAV-04|Approved| ...AlreadyRegistered...,SamePlayerCannotRegisterTwice       |second attempt returns 409|
|KRAV-05|Approved| TournamentFull, HasRoom, SeventeenthPlayerIsRefused         ||
|KRAV-06|Approved| GetPlayersAsync...,RegisteredPlayerShowsUp...               |participants listed|
|KRAV-07|Approved| TournamentServiceDrawTests, DrawWithEight..., DrawWithSeven...||

All seven requirements are met sicne the automated tests are passing.  