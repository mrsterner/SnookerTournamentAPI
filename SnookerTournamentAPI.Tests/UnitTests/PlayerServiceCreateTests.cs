using Moq;
using SnookerTournamentAPI.Models;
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
    
    private static Player NewPlayer(string email)
    {
        return new Player { FirstName = "John", LastName = "Smith", Email = email };
    }
    
    [Fact]
    public async Task CreateAsync_NewEmail_AddsPlayerAndReturnsCreated()
    {
        players.Setup(r => r.EmailExistsAsync("john@example.com")).ReturnsAsync(false);
        
        var result = await sut.CreateAsync(NewPlayer("john@example.com"));
        
        Assert.Equal(CreatePlayerStatus.Created, result.Status);
        Assert.NotNull(result.Player);
        players.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Once());
    }
    
    [Fact]
    public async Task CreateAsync_EmailAlreadyExists_ReturnsEmailAlreadyRegisteredDontSave()
    {
        players.Setup(r => r.EmailExistsAsync("john@example.com")).ReturnsAsync(true);
        
        var result = await sut.CreateAsync(NewPlayer("john@example.com"));
        
        Assert.Equal(CreatePlayerStatus.EmailAlreadyRegistered, result.Status);
        Assert.Null(result.Player);
        players.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never());
    }
    
    [Theory]
    [InlineData("JOHN@example.com")]
    [InlineData(" john@example.com ")]
    public async Task CreateAsync_ComparesEmailsAfterTrimmingAndIgnoringCase(string typed)
    {
        players.Setup(r => r.EmailExistsAsync("john@example.com")).ReturnsAsync(true);
        
        var result = await sut.CreateAsync(NewPlayer(typed));
        
        Assert.Equal(CreatePlayerStatus.EmailAlreadyRegistered, result.Status);
    }
}