using Microsoft.EntityFrameworkCore;
using CasinoApp.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// --- SEKCJA SERWISÓW (Dependency Injection) ---

// 1. Dodajemy obsługę widoków i kontrolerów
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
// 2. Konfiguracja bazy danych SQLite (plik casino.db)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=casino.db"));

// 3. Konfiguracja Identity (Logowanie i Role)
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false; //hasło nie musi mieć cyfr
    options.Password.RequiredLength = 4;   //  min 4 znaki
})
.AddRoles<IdentityRole>() 
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultUI();

var app = builder.Build();

// --- (Middleware) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // 1. Tworzymy rolę Admin
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // 2. ustaw email admina
    string adminEmail = "admin@kasyno.pl"; 

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser != null)
    {
        // Sprawdzamy, czy użytkownik już ma rolę Admin
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

app.MapRazorPages(); 
app.Run();