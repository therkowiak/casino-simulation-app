using System.ComponentModel.DataAnnotations;

namespace CasinoApp.Models;

public class Bet
{
    public int Id { get; set; }
    public string GameType { get; set; } = "Dice";
    [Required]
    [CustomMinBet(10)] // wymóg własnego walidatora
    public decimal Amount { get; set; }
    public double Multiplier { get; set; }
    public int PlayerId { get; set; }
    public virtual Player? Player { get; set; }
}

public class CustomMinBetAttribute : ValidationAttribute
{
    private readonly decimal _minBet;
    public CustomMinBetAttribute(int minBet) => _minBet = minBet;
    protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
    {
        if (value is decimal val && val < _minBet) return new ValidationResult("Min 10 PLN!");
        return ValidationResult.Success;
    }
}