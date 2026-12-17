using Moq;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests;

public class TournamentServiceRegistrationTests
{
    private Mock<ITournamentRepository> tournaments = new();
    private Mock<IPlayerRepository> players = new();
    private TournamentService sut;
    
    public TournamentServiceRegistrationTests()
    {
        sut = new TournamentService(tournaments.Object, players.Object);
    }

    [Fact]
    public async Task RegisterPlayerAsync_WithExistingPlayerAndTournament_ReturnsSuccessAndSavesRegistration()
    {
    }

    [Fact]
    public async Task RegisterPlayerAsync_WhenPlayerIsNotRegistered_ReturnsPlayerNotFound()
    {
    }

    [Fact]
    public async Task RegisterPlayerAsync_WhenTournamentDoesNotExist_ReturnsTournamentNotFound()
    {
    }
}