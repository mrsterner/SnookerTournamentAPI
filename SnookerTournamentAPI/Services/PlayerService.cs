using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repository;

        public PlayerService(IPlayerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Player>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Player?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<CreatePlayerResult> CreateAsync(Player player)
        {
            player.Email = player.Email.Trim().ToLowerInvariant();
            if (await _repository.EmailExistsAsync(player.Email))
            {
                return new CreatePlayerResult(CreatePlayerStatus.EmailAlreadyRegistered, null);
            }
            
            await _repository.AddAsync(player);
            
            return new CreatePlayerResult(CreatePlayerStatus.Created, player);
        }
    }
    
}
