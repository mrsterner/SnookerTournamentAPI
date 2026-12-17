using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests;

public class TournamentServiceRegistrationTests
{
    private readonly Mock<IPlayerRepository> players = new();
    private readonly TournamentService sut;
    private readonly Mock<ITournamentRepository> tournaments = new();

    public TournamentServiceRegistrationTests()
    {
        sut = new TournamentService(tournaments.Object, players.Object);
    }
    
    [Fact]
    public async Task RegisterPlayerAsync_WithExistingPlayerAndTournament_ReturnsSuccessAndSavesRegistration()
    {
        int tournamentId = 1;
        int playerId = 1;
        
        tournaments.Setup(r => r.GetByIdAsync(tournamentId))
            .ReturnsAsync(new Tournament
            {
                Id = tournamentId,
                Name = "Test of Ages"
            });

        players.Setup(r => r.GetByIdAsync(playerId))
            .ReturnsAsync(new Player
            {
                Id = playerId,
                FirstName = "Test",
                LastName = "Player",
                Email = "example@example.com"
            });

        var result = await sut.RegisterPlayerAsync(tournamentId, playerId);

        Assert.Equal(RegistrationResult.Success, result);
        tournaments.Verify(r => r.AddRegistrationAsync(
            It.Is<TournamentRegistration>(x => x.TournamentId == tournamentId && x.PlayerId == playerId)), Times.Once());
    }

    [Fact]
    public async Task RegisterPlayerAsync_WhenPlayerIsNotRegistered_ReturnsPlayerNotFound()
    {
        tournaments.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Tournament
        {
            Id = 1, 
            Name = "Test Open"
        });
        players.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Player?)null);
        
        var result = await sut.RegisterPlayerAsync(1, 99);
        
        Assert.Equal(RegistrationResult.PlayerNotFound, result);
        tournaments.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never());
    }

    [Fact]
    public async Task RegisterPlayerAsync_WhenTournamentDoesNotExist_ReturnsTournamentNotFound()
    {
        tournaments.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);
        var result = await sut.RegisterPlayerAsync(99, 1);
        
        Assert.Equal(RegistrationResult.TournamentNotFound, result);
        tournaments.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never());
    }
}