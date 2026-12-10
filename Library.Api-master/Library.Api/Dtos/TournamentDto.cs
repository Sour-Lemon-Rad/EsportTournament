using System.ComponentModel.DataAnnotations;

namespace esportTournamentApi.Dtos;

    public class TournamentDto
    {
    [Required(ErrorMessage = "Vyplň název turnaje.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Vyplň název hry.")]
    public string Game { get; set; } = "";

    [Required(ErrorMessage = "Vyplň datum turnaje.")]
    public DateTime? Date { get; set; }
    }