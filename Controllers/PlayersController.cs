using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasinoApp.Data;
using CasinoApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace CasinoApp.Controllers;

[Authorize]
public class PlayersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    // Konstruktor wstrzykujący oba serwery danych
    public PlayersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // --- LISTA (TYLKO ADMIN) ---
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var players = await _context.Players
            .OrderByDescending(p => (double)p.Balance)
            .ToListAsync();
        return View(players);
    }

    // --- SZCZEGÓŁY (TYLKO ADMIN) ---
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var player = await _context.Players.FirstOrDefaultAsync(m => m.Id == id);
        if (player == null) return NotFound();
        return View(player);
    }
    // --- TWORZENIE ---
    // GET: Players/Create
    public IActionResult Create()
    {
        var currentUser = User.Identity?.Name ?? "";

        if (!User.IsInRole("Admin") && _context.Players.Any(p => p.Nickname == currentUser))
        {
            return RedirectToAction("Index", "Home");
        }

        var player = new Player 
        { 
            Nickname = User.IsInRole("Admin") ? "" : currentUser, 
            Balance = 1000 
        };

        return View(player);
    }

    // POST: Players/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nickname,Balance")] Player player)
    {
        // 1. Wymuszanie nicku dla zwykłego gracza
        if (!User.IsInRole("Admin")) 
        {
            player.Nickname = User.Identity?.Name ?? "Nieznany";
        }

        // 2. WALIDACJA INTEGRALNOŚCI: Czy takie konto użytkownika w ogóle istnieje?
        var identityUser = await _userManager.FindByNameAsync(player.Nickname);
        if (identityUser == null)
        {
            ModelState.AddModelError("Nickname", "Nie znaleziono konta systemowego o takim loginie! Najpierw załóż konto w Panelu Kont.");
        }

        // 3. WALIDACJA UNIKALNOŚCI: Czy ten użytkownik ma już przypisany portfel?
        bool profileExists = await _context.Players.AnyAsync(p => p.Nickname == player.Nickname);
        if (profileExists)
        {
            ModelState.AddModelError("Nickname", "Ten użytkownik posiada już aktywny portfel gracza.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(player);
            await _context.SaveChangesAsync();
            return User.IsInRole("Admin") ? RedirectToAction(nameof(Index)) : RedirectToAction("Index", "Home");
        }

        return View(player);
    }

    // --- EDYCJA (TYLKO ADMIN) ---
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var player = await _context.Players.FindAsync(id);
        if (player == null) return NotFound();
        return View(player);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nickname,Balance")] Player player)
    {
        if (id != player.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(player);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Players.Any(e => e.Id == player.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(player);
    }

    // --- USUWANIE (TYLKO ADMIN) ---
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var player = await _context.Players.FirstOrDefaultAsync(m => m.Id == id);
        if (player == null) return NotFound();
        return View(player);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player != null)
        {
            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}