using Moq;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests;

public class TournamentServiceDrawTests
{
    private readonly Mock<ITournamentRepository> tournaments = new();
    private readonly Mock<IPlayerRepository> players = new();
    private readonly TournamentService sut;
    
    public TournamentServiceDrawTests()
    {
        sut = new TournamentService(tournaments.Object, players.Object);
    }
    
    
}