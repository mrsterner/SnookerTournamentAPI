using System.Net;
using System.Net.Http.Json;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests.IntegrationTests;

public class PlayerApiTests : IClassFixture<SnookerApiFactory>
{
    private readonly HttpClient client;
    
    public PlayerApiTests(SnookerApiFactory factory)
    {
        client = factory.CreateClient();
    }
    
    [Fact]
    public async Task RegisterPlayerReturnsCreatedAndPlayerCanBeGot()
    {
        var request = new Player
        {
            FirstName = "Matt", LastName = "Smith", Email = $"{Guid.NewGuid()}@example.com"
        };
        var created = await client.PostAsJsonAsync("/api/players", request);
        var player = await created.Content.ReadFromJsonAsync<Player>();
        var fetched = await client.GetAsync($"/api/players/{player!.Id}");
        
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
    }
    
    [Fact]
    public async Task RegisterTheSameEmailTwiceIsRefused()
    {
        var email = $"{Guid.NewGuid()}@example.com";
        var first = new Player
        {
            FirstName = "John", 
            LastName = "One", Email = email
        };
        var other = new Player
        {
            FirstName = "Sue", 
            LastName = "Two", Email = email
        };
        await client.PostAsJsonAsync("/api/players", first);
        var second = await client.PostAsJsonAsync("/api/players", other);
        
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }
    
    [Fact]
    public async Task GettingUnknownPlayerReturnsNotFound()
    {
        var response = await client.GetAsync("/api/players/999999");
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task GetAllPlayersIncludesPlayerThatWasJustRegistered()
    {
        var request = new Player
        {
            FirstName = "John", LastName = "Smith", Email = $"{Guid.NewGuid()}@example.com"
        };
        var response = await client.PostAsJsonAsync("/api/players", request);
        var created = await response.Content.ReadFromJsonAsync<Player>();
        var all = await client.GetFromJsonAsync<List<Player>>("/api/players");
        
        Assert.Contains(all!, p => p.Id == created!.Id);
    }
}