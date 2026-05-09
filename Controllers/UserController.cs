using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasinoApp.Data; // Musisz mieć dostęp do bazy
using CasinoApp.Models;

namespace CasinoApp.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context; // PRZYWRÓCONE POLE

    // Konstruktor musi przyjmować oba obiekty
    public UsersController(UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context; // PRZYWRÓCONE PRZYPISANIE
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        return View(users);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError("", "Email i hasło są wymagane.");
            return View();
        }

        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded) return RedirectToAction(nameof(Index));

        foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();
        if (user.UserName == User.Identity?.Name) return BadRequest("Nie możesz zmienić własnych uprawnień.");

        if (await _userManager.IsInRoleAsync(user, "Admin"))
            await _userManager.RemoveFromRoleAsync(user, "Admin");
        else
            await _userManager.AddToRoleAsync(user, "Admin");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (user.UserName == User.Identity?.Name) 
            return BadRequest("Nie możesz usunąć własnego konta.");

        // 1. Usuwamy portfel gracza (Integralność danych)
        var player = await _context.Players.FirstOrDefaultAsync(p => p.Nickname == user.UserName);
        if (player != null)
        {
            _context.Players.Remove(player);
        }

        // 2. Usuwamy konto Identity
        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded) return BadRequest("Błąd podczas usuwania użytkownika.");

        // 3. Zapisujemy zmiany w bazie
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}