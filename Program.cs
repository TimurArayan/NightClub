using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NightClub.Data;

var builder = WebApplication.CreateBuilder(args);

// =======================================
// Подключение к SQLite
// =======================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// =======================================
// Identity
// =======================================
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultUI();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// =======================================
// Middleware pipeline
// =======================================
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

// =======================================
// Аккаунты (редиректы)
// =======================================
app.MapGet("/Account/Register", context =>
{
    context.Response.Redirect("/Identity/Account/Register");
    return Task.CompletedTask;
});

app.MapGet("/Account/Login", context =>
{
    context.Response.Redirect("/Identity/Account/Login");
    return Task.CompletedTask;
});

app.MapPost("/Account/Logout", async context =>
{
    var signInManager = context.RequestServices.GetRequiredService<SignInManager<IdentityUser>>();
    await signInManager.SignOutAsync();
    context.Response.Redirect("/");
});

// =======================================
// Маршруты
// =======================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// =======================================
// Создание ролей и администратора
// =======================================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = new[] { "Admin", "User", "Worker" };

    // Создаём роли, если их ещё нет
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Создаём администратора
    string adminEmail = "admin@club.com";
    string adminPassword = "Admin123!"; // можешь поменять
    var admin = await userManager.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    // Всем пользователям без ролей — роль "User"
    foreach (var user in userManager.Users.ToList())
    {
        var rolesForUser = await userManager.GetRolesAsync(user);
        if (rolesForUser.Count == 0)
        {
            await userManager.AddToRoleAsync(user, "User");
        }
    }
}

app.Run();
