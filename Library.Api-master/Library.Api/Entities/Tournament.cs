namespace esportTournamentApi.Entities
{
    public class Tournament
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Game { get; set; } = "";
        public DateTime Date { get; set; }
    }
}