using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests.IntegrationTests;

public class TournamentApiTests : IClassFixture<SnookerApiFactory>
{
    private readonly SnookerApiFactory factory;
    private readonly HttpClient client;
    
    public TournamentApiTests(SnookerApiFactory factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }
    
    private async Task<int> SeedTournamentAsync(int registeredPlayers = 0)
    {
        var tournamentId = 0;
        
        await factory.SeedAsync(async db =>
        {
            var tournament = new Tournament { Name = $"Test Open {Guid.NewGuid()}" };
            db.Tournaments.Add(tournament);
            for (var i = 0; i < registeredPlayers; i++)
            {
                var player = new Player
                {
                    FirstName = "Seed", LastName = $"P{i}", Email = $"{Guid.NewGuid()}@example.com"
                };
                
                db.TournamentRegistrations.Add(new TournamentRegistration { Tournament = tournament, Player = player });
            }
            
            await db.SaveChangesAsync();
            tournamentId = tournament.Id;
        });
        
        return tournamentId;
    }
    
    private async Task<Player> CreatePlayerAsync()
    {
        var request = new Player
        {
            FirstName = "Test", LastName = "Player", Email = $"{Guid.NewGuid()}@example.com"
        };
        var response = await client.PostAsJsonAsync("/api/players", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Player>())!;
    }
    
    [Fact]
    public async Task RegisteredPlayerShowsUpInTournamentPlayerList()
    {
        // Arrange
        var tournamentId = await SeedTournamentAsync();
        var player = await CreatePlayerAsync();
        
        // Act
        var registration = await client.PostAsJsonAsync(
            $"/api/tournaments/{tournamentId}/registrations", player.Id);
        
        var participants = await client.GetFromJsonAsync<List<Player>>(
            $"/api/tournaments/{tournamentId}/players");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        Assert.Contains(participants!, p => p.Id == player.Id);
    }
    
    [Fact]
    public async Task UnknownPlayerCannotBeRegistered()
    {
        var tournamentId = await SeedTournamentAsync();
        var response = await client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", 999999);
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task SamePlayerCannotRegisterTwice()
    {
        var tournamentId = await SeedTournamentAsync();
        var player = await CreatePlayerAsync();
        
        await client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", player.Id);
        var second = await client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", player.Id);
        
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }
    
    [Fact]
    public async Task SeventeenthPlayerIsRefused()
    {
        // Arrange
        var tournamentId = await SeedTournamentAsync(registeredPlayers: 16);
        var extra = await CreatePlayerAsync();
        
        // Act
        var response = await client.PostAsJsonAsync($"/api/tournaments/{tournamentId}/registrations", extra.Id);
        
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
    
    [Fact]
    public async Task DrawWithEightPlayersCreatesFourSavedMatches()
    {
        var tournamentId = await SeedTournamentAsync(registeredPlayers: 8);
        var response = await client.PostAsync($"/api/tournaments/{tournamentId}/draw", null);
        var matches = await response.Content.ReadFromJsonAsync<List<Match>>();
        var stored = await factory.QueryAsync(db => db.Matches.CountAsync(m => m.TournamentId == tournamentId));
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(4, matches!.Count);
        Assert.Equal(4, stored);
    }
    
    [Fact]
    public async Task DrawWithSevenPlayersIsRefusedDontSave()
    {
        var tournamentId = await SeedTournamentAsync(registeredPlayers: 7);
        var response = await client.PostAsync($"/api/tournaments/{tournamentId}/draw", null);
        var stored = await factory.QueryAsync(db => db.Matches.CountAsync(m => m.TournamentId == tournamentId));
        
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(0, stored);
    }
}