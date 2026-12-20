using Moq;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests;

public class PlayerServiceCreateTests
{
    private readonly Mock<IPlayerRepository> players = new();
    private readonly PlayerService sut;
    
    public PlayerServiceCreateTests()
    {
        sut = new PlayerService(players.Object);
    }
    
    [Fact]
    public async Task CreateAsync_NewEmail_AddsPlayerAndReturnsCreated()
    {
    }
    
    [Fact]
    public async Task CreateAsync_EmailAlreadyExists_ReturnsEmailAlreadyRegisteredDontSave()
    {
    }
}