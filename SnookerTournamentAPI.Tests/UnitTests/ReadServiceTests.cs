using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests;

public class ReadServiceTests
{
    private Mock<IPlayerRepository> players = new();
    private Mock<ITournamentRepository> tournaments = new();
    
    [Fact]
    public async Task GetAllAsync_ReturnsAllPlayersFromRepository()
    {
        var stored = new List<Player>
        {
            new() { 
                Id = 1, 
                FirstName = "John", 
                LastName = "One",
                Email = "a@example.com" 
            },
            new()
            {
                Id = 2, 
                FirstName = "Sue",
                LastName = "Two", 
                Email = "b@example.com"
            }
        };
        players.Setup(r => r.GetAllAsync()).ReturnsAsync(stored);
        var sut = new PlayerService(players.Object);
        var result = await sut.GetAllAsync();
        
        Assert.Equal(2, result.Count);
    }
}