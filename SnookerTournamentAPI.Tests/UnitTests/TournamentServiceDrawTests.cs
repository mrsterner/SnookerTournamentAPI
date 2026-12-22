using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using Match = SnookerTournamentAPI.Models.Match;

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
    
    private void TournamentWithPlayers(int tournamentId, int playerCount)
    {
        var playerList = Enumerable.Range(1, playerCount)
            .Select(i => new Player
            {
                Id = i, FirstName = $"First{i}", LastName = $"Last{i}", Email = $"p{i}@example.com"
            })
            .ToList();
        
        tournaments.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(
            new Tournament 
            { 
                Id = tournamentId, 
                Name = "Test Open" 
            });
        tournaments.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(playerList);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(7)]
    public async Task DrawMatchesAsync_FewerThanEightPlayers_ReturnsTooFewPlayersDontSave(int count)
    {
        TournamentWithPlayers(1, count);
        var result = await sut.DrawMatchesAsync(1);
        
        Assert.Equal(DrawStatus.TooFewPlayers, result.Status);
        tournaments.Verify(r => r.AddMatchesAsync(It.IsAny<List<Match>>()), Times.Never());
    }
    
    [Theory]
    [InlineData(9)]
    [InlineData(11)]
    [InlineData(15)]
    public async Task DrawMatchesAsync_OddNumberOfPlayers_ReturnsOddNumberDontSave(int count)
    {
        TournamentWithPlayers(1, count);
        var result = await sut.DrawMatchesAsync(1);
        
        Assert.Equal(DrawStatus.OddNumberOfPlayers, result.Status);
        tournaments.Verify(r => r.AddMatchesAsync(It.IsAny<List<Match>>()), Times.Never());
    }
    
    [Fact]
    public async Task DrawMatchesAsync_TournamentDoesNotExist_ReturnsTournamentNotFound()
    {
        tournaments.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);
        var result = await sut.DrawMatchesAsync(99);
        
        Assert.Equal(DrawStatus.TournamentNotFound, result.Status);
    }
    
    [Theory]
    [InlineData(8)]
    [InlineData(10)]
    [InlineData(16)]
    public async Task DrawMatchesAsync_ValidPlayerCount_CreatesHalfAsManyMatchesSavesThemOnce(int count)
    {
        TournamentWithPlayers(1, count);
        var result = await sut.DrawMatchesAsync(1);
        
        Assert.Equal(DrawStatus.Success, result.Status);
        Assert.Equal(count / 2, result.Matches.Count);
        tournaments.Verify(r => r.AddMatchesAsync(It.Is<List<Match>>(m => m.Count == count / 2)), Times.Once());
    }
    
    [Theory]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(16)]
    public async Task DrawMatchesAsync_EveryPlayerAppearsExactlyOnce(int count)
    {
        TournamentWithPlayers(1, count);

        var result = await sut.DrawMatchesAsync(1);

        var drawn = result.Matches
            .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
            .OrderBy(id => id)
            .ToList();
        Assert.Equal(Enumerable.Range(1, count), drawn);
    }

    [Fact]
    public async Task DrawMatchesAsync_NeverPairsAPlayerWithThemselves()
    {
        TournamentWithPlayers(1, 16);

        var result = await sut.DrawMatchesAsync(1);

        Assert.All(result.Matches, m => Assert.NotEqual(m.Player1Id, m.Player2Id));
    }
}