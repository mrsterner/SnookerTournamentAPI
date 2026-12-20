using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services;

public enum DrawStatus
{
    Success,
    TournamentNotFound,
    TooFewPlayers,
    OddNumberOfPlayers
}
public record DrawResult(DrawStatus Status, List<Match> Matches);