using System.Net;
using System.Net.Http.Json;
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
        var tournamentId = await SeedTournamentAsync();
        var player = await CreatePlayerAsync();
        
        var registration = await client.PostAsJsonAsync(
            $"/api/tournaments/{tournamentId}/registrations", player.Id);
        
        var participants = await client.GetFromJsonAsync<List<Player>>(
            $"/api/tournaments/{tournamentId}/players");
        
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        Assert.Contains(participants!, p => p.Id == player.Id);
    }
}