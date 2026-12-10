using esportTournamentApi.Entities;
using esportTournamentApi.Repositories;
using esportTournamentApi.Dtos;
namespace esportTournamentApi.Services
{
    public class TournamentServices
    {
        private readonly ITournamentRepository _repository;

        public TournamentServices(ITournamentRepository repository)
        {
            _repository = repository;
            Console.WriteLine("Vytvořen TournamentService");
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetByIdAsync(id);
        }
        public Task<Tournament> CreateAsync(TournamentDto dto)
        {
            return _repository.CreateAsync(ToTournament(dto));
        }

        public Task<bool> UpdateAsync(int id, TournamentDto dto)
        {
            return _repository.UpdateAsync(id, ToTournament(dto));
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

        private static Tournament ToTournament(TournamentDto dto)
        {
            return new Tournament
            {
                Name = dto.Name.Trim(),
                Game = dto.Game.Trim(),
                Date = dto.Date!.Value
            };
        }
    }
}