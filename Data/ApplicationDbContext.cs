using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CasinoApp.Models;

namespace CasinoApp.Data;

public class ApplicationDbContext : IdentityDbContext 
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Bet> Bets => Set<Bet>();
}