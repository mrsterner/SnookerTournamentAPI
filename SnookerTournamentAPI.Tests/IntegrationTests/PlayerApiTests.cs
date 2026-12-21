namespace SnookerTournamentAPI.Tests.IntegrationTests;

public class PlayerApiTests : IClassFixture<SnookerApiFactory>
{
    private readonly HttpClient client;
    
    public PlayerApiTests(SnookerApiFactory factory)
    {
        client = factory.CreateClient();
    }
    
    
    
}