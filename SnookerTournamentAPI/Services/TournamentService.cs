using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        
        public const int MaxPlayers = 16;
        public const int MinPlayersForDraw = 8;
        
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;

        public TournamentService(ITournamentRepository tournamentRepository,
        IPlayerRepository playerRepository)
        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _tournamentRepository.GetByIdAsync(id);
        }

        public async Task<RegistrationResult> RegisterPlayerAsync(
            int tournamentId, int playerId)
        {
            var tournament =
                await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
                return RegistrationResult.TournamentNotFound;

            var player =
                await _playerRepository.GetByIdAsync(playerId);

            if (player is null)
                return RegistrationResult.PlayerNotFound;

            var alreadyRegistered = await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId);
            if (alreadyRegistered)
                return RegistrationResult.AlreadyRegistered;

            var registered = await _tournamentRepository.GetRegistrationCountAsync(tournamentId);
            if (registered >= MaxPlayers)
                return RegistrationResult.TournamentFull;

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<DrawResult> DrawMatchesAsync(int tournamentId)
        {
            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
            if (tournament is null)
            {
                return new DrawResult(DrawStatus.TournamentNotFound, new List<Match>());
            }
            
            var players = await _tournamentRepository.GetPlayersAsync(tournamentId);
            if (players.Count < MinPlayersForDraw)
            {
                return new DrawResult(DrawStatus.TooFewPlayers, new List<Match>());
            }
            
            if (players.Count % 2 != 0)
            {
                return new DrawResult(DrawStatus.OddNumberOfPlayers, new List<Match>());
            }
            
            var matches = CreateDraw(tournamentId, players);
            await _tournamentRepository.AddMatchesAsync(matches);
            return new DrawResult(DrawStatus.Success, matches);
        }

        private static List<Match> CreateDraw(int tournamentId, List<Player> players)
        {
            var shuffled = players.ToArray();
            Random.Shared.Shuffle(shuffled);
            var matches = new List<Match>();
            
            for (var i = 0; i < shuffled.Length; i += 2)
            {
                matches.Add(new Match
                {
                    TournamentId = tournamentId,
                    Player1Id = shuffled[i].Id,
                    Player2Id = shuffled[i + 1].Id
                });
            }
            return matches;
        }
    }
}
