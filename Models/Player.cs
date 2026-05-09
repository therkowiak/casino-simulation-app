using System.ComponentModel.DataAnnotations;

namespace CasinoApp.Models;

public class Player
{
    public int Id { get; set; }
    [Required]
    public string Nickname { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public virtual ICollection<Bet> Bets { get; set; } = new List<Bet>();
}