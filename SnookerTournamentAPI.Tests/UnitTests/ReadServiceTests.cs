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
    
    [Fact]
    public async Task GetByIdAsync_PlayerExists_ReturnsThatPlayer()
    {
        const int id = 5;
        players.Setup(r => r.GetByIdAsync(id))
            .ReturnsAsync(new Player { Id = id, FirstName = "John", LastName = "One", Email = "a@example.com" });
        
        var sut = new PlayerService(players.Object);
        var result = await sut.GetByIdAsync(id);
        
        Assert.Equal(id, result!.Id);
    }
    
    [Fact]
    public async Task GetByIdAsync_PlayerIsMissing_ReturnsNull()
    {
        const int id = 99;
        players.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Player?)null);
        var sut = new PlayerService(players.Object);
        var result = await sut.GetByIdAsync(id);
        
        Assert.Null(result);
    }
    
    [Fact]
    public async Task GetPlayersAsync_ReturnsTheTournamentParticipants()
    {
        const int id = 1;
        const int tournamentId = 7;
        var participants = new List<Player>
        {
            new() { Id = id, FirstName = "John", LastName = "One", Email = "a@example.com" }
        };
        tournaments.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(participants);
        var sut = new TournamentService(tournaments.Object, players.Object);
        var result = await sut.GetPlayersAsync(tournamentId);
        
        Assert.Single(result);
        Assert.Equal(id, result[0].Id);
    }
}