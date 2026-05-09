using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CasinoApp.Data;
using CasinoApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace CasinoApp.Controllers;

[Authorize]
public class GameController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public GameController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // --- POMOCNICZE ---
    private async Task<Player?> GetCurrentPlayer()
    {
        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName)) return null;
        return await _context.Players.FirstOrDefaultAsync(p => p.Nickname == userName);
    }

    // --- DOŁADOWANIE SALDA ---
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TopUp(decimal amount)
    {
        var player = await GetCurrentPlayer();
        if (player == null || amount <= 0) return RedirectToAction("Index", "Home");

        player.Balance += amount;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Zasilono konto kwotą {amount:C}!";
        return Redirect(Request.Headers["Referer"].ToString()); // Wraca na stronę, na której był gracz
    }

    // --- KOŚCI ---
    public async Task<IActionResult> Dice()
    {
        var player = await GetCurrentPlayer();
        ViewBag.Balance = player?.Balance ?? 0;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlayDice(decimal betAmount, string prediction)
    {
        var player = await GetCurrentPlayer();
        if (player == null || player.Balance < betAmount) return BadRequest("Brak środków!");

        TempData["LastBetAmount"] = betAmount.ToString();
        TempData["LastPrediction"] = prediction; // Zapamiętujemy wybór (lower/higher)

        Random rng = new Random();
        int roll = rng.Next(1, 7);

        bool isWin = (prediction == "lower" && roll < 4) || (prediction == "higher" && roll > 3);
        double multiplier = isWin ? 2.0 : 0.0;

        await ProcessBet(player, betAmount, "Dice", multiplier);

        //Przekazujemy samą cyfrę rzutu
        TempData["RollValue"] = roll;
        TempData["ResultText"] = isWin ? "WYGRANA!" : "PRZEGRANA";
        TempData["Multiplier"] = multiplier.ToString("F2");

        return RedirectToAction(nameof(Dice));
    }

    // --- SLOTY ---
    public async Task<IActionResult> Slots()
    {
        var player = await GetCurrentPlayer();
        ViewBag.Balance = player?.Balance ?? 0;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaySlots(decimal betAmount)
    {
        var player = await GetCurrentPlayer();
        if (player == null || player.Balance < betAmount) return BadRequest("Brak środków!");

        TempData["LastBetAmount"] = betAmount.ToString();

        Random rng = new Random();
        int[,] grid = new int[3, 3];

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                // Losujemy z większego zakresu, aby kontrolować rzadkość Jokera
                int chance = rng.Next(1, 101); // 1 - 100

                if (chance <= 5) // Tylko 4% szans na Jokera (0)
                {
                    grid[i, j] = 0;
                }
                else
                {
                    grid[i, j] = rng.Next(1, 10); // Standardowe cyfry 1-9 (pozostałe 98%)
                }
            }
        }

        double totalMultiplier = 0;
        int winningLinesCount = 0;

        var lines = new[] {
        new[] { grid[0,0], grid[0,1], grid[0,2] },
        new[] { grid[1,0], grid[1,1], grid[1,2] },
        new[] { grid[2,0], grid[2,1], grid[2,2] },
        new[] { grid[0,0], grid[1,0], grid[2,0] },
        new[] { grid[0,1], grid[1,1], grid[2,1] },
        new[] { grid[0,2], grid[1,2], grid[2,2] },
        new[] { grid[0,0], grid[1,1], grid[2,2] },
        new[] { grid[0,2], grid[1,1], grid[2,0] }
    };

        foreach (var line in lines)
        {
            var distinctSymbols = line.Where(s => s != 0).Distinct().ToList();
            if (distinctSymbols.Count <= 1)
            {
                int symbol = distinctSymbols.Count == 0 ? 0 : distinctSymbols[0];
                // Mnożniki zgodnie z tabelą
                double lineMult = symbol == 7 ? 15.0 : (symbol == 0 ? 20.0 : 1.5 + (symbol * 0.5));
                totalMultiplier += lineMult;
                winningLinesCount++;
            }
        }

        await ProcessBet(player, betAmount, "Slots 3x3", totalMultiplier);

        string gridString = "";
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                gridString += grid[i, j].ToString();

        TempData["SlotGrid"] = gridString;
        TempData["Multiplier"] = totalMultiplier.ToString("F2");
        TempData["Result"] = totalMultiplier > 0 ? $"TRAFIONO LINII: {winningLinesCount}!" : "SPRÓBUJ PONOWNIE!";

        return RedirectToAction(nameof(Slots));
    }

    // --- RULETKA ---
    public async Task<IActionResult> Roulette()
    {
        var player = await GetCurrentPlayer();
        ViewBag.Balance = player?.Balance ?? 0;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlayRoulette(decimal betAmount, string betType, string betValue)
    {
        if (string.IsNullOrEmpty(betType) || string.IsNullOrEmpty(betValue))
        {
            TempData["Error"] = "Musisz najpierw wybrać pole na stole!";
            return RedirectToAction(nameof(Roulette));
        }

        var player = await GetCurrentPlayer();
        if (player == null || player.Balance < betAmount) return BadRequest("Brak środków!");

        Random rng = new Random();
        int drawnNumber = rng.Next(0, 37);

        // --- KOLORY RULETKI ---
        int[] redNumbers = { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };
        string drawnColor = drawnNumber == 0 ? "Green" : (redNumbers.Contains(drawnNumber) ? "Red" : "Black");
        // --------------------------------

        double multiplier = 0;
        if (betType == "color" && betValue == drawnColor) multiplier = 2.0;
        if (betType == "number" && betValue == drawnNumber.ToString()) multiplier = 36.0;

        await ProcessBet(player, betAmount, "Roulette", multiplier);

        TempData["DrawnNumber"] = drawnNumber;
        TempData["Result"] = $"Wynik: {drawnNumber} ({drawnColor})";
        TempData["Multiplier"] = multiplier.ToString("F2");

        return RedirectToAction(nameof(Roulette));
    }

    private async Task ProcessBet(Player player, decimal amount, string type, double multiplier)
    {
        var bet = new Bet { GameType = type, Amount = amount, Multiplier = multiplier, PlayerId = player.Id };
        player.Balance = player.Balance - amount + (amount * (decimal)multiplier);
        _context.Bets.Add(bet);
        await _context.SaveChangesAsync();
    }

    
    //--- HISTORIA ZAKŁADÓW ---
   public async Task<IActionResult> History()
{
    var player = await GetCurrentPlayer();

    // Jeśli nie ma gracza, przymusowo wysyłamy do tworzenia profilu (jak w HomeController)
    if (player == null)
    {
        return RedirectToAction("Create", "Players"); 
    }
    //(wymagane LINQ)
    // Pobieramy zakłady przypisane do ID tego konkretnego gracza
    var history = await _context.Bets
        .Where(b => b.PlayerId == player.Id)
        .OrderByDescending(b => b.Id) // Najnowsze na górze
        .Take(20)                     // Ostatnie 20 zakładów
        .ToListAsync();

    return View(history);
}
}