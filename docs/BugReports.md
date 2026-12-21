**Drawing a tournament returns a server error (500)**

When I try to draw a tournament I get a server error instead of a draw or a useful error message. I found it while testing in Swagger before I started working on KRAV-07.

**Steps to reproduce**
1. Start the API and open Swagger (http://localhost:5233/swagger)
2. Run POST /api/tournaments/1/draw

**Expected behavior**</br>
The draw is made if there are at least 8 players and an even number of them. Otherwise I should get an error message that explains why.

**Actual behavior** </br>
I always get 500 Internal Server Error. The console says: NotImplementedException

**Frequency**</br>
Every time.

**System information**</br>
Manjaro Linux, .NET 8, SQL Server on localhost, Swagger in Firefox

**Github issue**</br>
https://github.com/mrsterner/SnookerTournamentAPI/issues/1