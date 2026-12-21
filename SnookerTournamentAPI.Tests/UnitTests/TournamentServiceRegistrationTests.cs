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
    
    private void TournamentAndPlayerExist(int tournamentId, int playerId)
    {
        tournaments.Setup(r => r.GetByIdAsync(tournamentId))
            .ReturnsAsync(new Tournament { Id = tournamentId, Name = "Test Open" });
        players.Setup(r => r.GetByIdAsync(playerId))
            .ReturnsAsync(new Player
            {
                Id = playerId, FirstName = "Test", LastName = "Player", Email = "t@example.com"
            });
    }
    
    [Fact]
    public async Task RegisterPlayerAsync_WithExistingPlayerAndTournament_ReturnsSuccessAndSavesRegistration()
    {
        int tournamentId = 1;
        int playerId = 1;

        TournamentAndPlayerExist(tournamentId, playerId);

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
    
    [Fact]
    public async Task RegisterPlayerAsync_PlayerIsAlreadyRegistered_ReturnsRegisteredAndDontSave()
    {
        // Arrange
        TournamentAndPlayerExist(1, 10);
        tournaments.Setup(r => r.IsPlayerRegisteredAsync(1, 10)).ReturnsAsync(true);
        // Act
        var result = await sut.RegisterPlayerAsync(1, 10);
        // Assert
        Assert.Equal(RegistrationResult.AlreadyRegistered, result);
        tournaments.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never());
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(15)]
    public async Task RegisterPlayerAsync_TournamentHasRoom_ReturnsSuccess(int existing)
    {
        TournamentAndPlayerExist(1, 10);
        tournaments.Setup(r => r.GetRegistrationCountAsync(1)).ReturnsAsync(existing);
        
        var result = await sut.RegisterPlayerAsync(1, 10);
        
        Assert.Equal(RegistrationResult.Success, result);
    }
    
    [Theory]
    [InlineData(16)]
    [InlineData(17)]
    public async Task RegisterPlayerAsync_TournamentHasNoRoom_ReturnsTournamentFull(int existing)
    {
        // Arrange
        TournamentAndPlayerExist(1, 10);
        tournaments.Setup(r => r.GetRegistrationCountAsync(1)).ReturnsAsync(existing);
        
        // Act
        var result = await sut.RegisterPlayerAsync(1, 10);
        
        // Assert
        Assert.Equal(RegistrationResult.TournamentFull, result);
        tournaments.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never());
    }
}