using esportTournamentApi.Entities;

namespace esportTournamentApi.Repositories
{
    public class InMemoryTournamentRepository : ITournamentRepository
    {
        private readonly List<Tournament> _tournaments = new List<Tournament>
        {
            new Tournament
            {
                Id = 1,Name = "Winter Cup",Game = "CS2",Date = new DateTime(2026, 12, 20)
            },
            new Tournament
            {
                Id = 2,Name = "Valorant Cup",Game = "Valorant",Date = new DateTime(2027, 1, 20)
            },
            new Tournament
            {
                Id = 3,Name = "League Cup",Game = "League of Legends",Date = new DateTime(2027, 2, 20)
            }
        }; // List na simulaci dat, později bude převzato z repository

        private readonly object _lock = new();
        private int _nextId = 4;

        public Task<List<Tournament>> GetAllAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_tournaments.ToList());
            }
        }

        public Task<Tournament?> GetByIdAsync(int id)
        {
            lock (_lock)
            {
                var tournament = _tournaments.FirstOrDefault(t => t.Id == id);
                return Task.FromResult(tournament);
            }
        }

        public Task<Tournament> CreateAsync(Tournament tournament)
        {
            lock (_lock)
            {
                tournament.Id = _nextId++;
                _tournaments.Add(tournament);
                return Task.FromResult(tournament);
            }
        }

        public Task<bool> UpdateAsync(int id, Tournament tournament)
        {
            lock (_lock)
            {
                int index = _tournaments.FindIndex(t => t.Id == id);

                if (index == -1)
                    return Task.FromResult(false);

                tournament.Id = id;
                _tournaments[index] = tournament;
                return Task.FromResult(true);
            }
        }

        public Task<bool> DeleteAsync(int id)
        {
            lock (_lock)
            {
                int deletedCount = _tournaments.RemoveAll(t => t.Id == id);
                return Task.FromResult(deletedCount > 0);
            }
        }
    }
}