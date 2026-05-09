using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasinoApp.Data;


namespace CasinoApp.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // 1. Jeśli użytkownik jest niezalogowany, pokaż stronę Index.cshtml (widok dla gości)
        if (User.Identity == null || !User.Identity.IsAuthenticated)
        {
            return View();
        }

        // 2. Pobierz nazwę zalogowanego użytkownika
        var userName = User.Identity.Name ?? "";

        // 3. Sprawdź, czy użytkownik posiada już rekord w tabeli Players
        var player = await _context.Players.FirstOrDefaultAsync(p => p.Nickname == userName);

        // 4. Jeśli użytkownik jest zalogowany, ale nie ma jeszcze profilu (nowe konto), 
        // przymusowo przekieruj go do formularza tworzenia gracza
        if (player == null)
        {
            return RedirectToAction("Create", "Players");
        }

        // 5. Jeśli wszystko jest w porządku (zalogowany + ma profil), wyświetl Dashboard.cshtml
        // Przekazujemy saldo, aby pasek salda na Dashboardzie nie był pusty
        ViewBag.Balance = player.Balance;

        return View("Dashboard");
    }

    // Akcja dla strony z informacją o braku uprawnień (Access Denied)
    public IActionResult AccessDenied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}