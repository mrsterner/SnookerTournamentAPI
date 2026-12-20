using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services;

public enum CreatePlayerStatus
{
    Created,
    EmailAlreadyRegistered
}
public record CreatePlayerResult(CreatePlayerStatus Status, Player? Player);