using GymManagementSystem.BLL.Mapping;
using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.PL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var webRootPath = builder.Environment.WebRootPath;
if (string.IsNullOrWhiteSpace(webRootPath))
{
    webRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
    builder.Environment.WebRootPath = webRootPath;
}
Directory.CreateDirectory(Path.Combine(webRootPath, "images", "members"));

builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GymDb")));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<GymDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<TrainerService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<PlanService>();
builder.Services.AddScoped<MembershipService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddAutoMapper(config => config.AddProfile<GymProfile>());
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(webRootPath)
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    await db.Database.MigrateAsync();

    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
    foreach (var roleName in new[] { "Admin", "Member" })
    {
        if (await roles.RoleExistsAsync(roleName)) continue;

        var roleResult = await roles.CreateAsync(new IdentityRole<int>(roleName));
        if (!roleResult.Succeeded)
            throw new InvalidOperationException($"Failed to create the {roleName} role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
    }

    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var admin = await users.FindByEmailAsync("admin@gym.local");
    if (admin is null)
    {
        admin = new ApplicationUser { UserName = "admin@gym.local", Email = "admin@gym.local", FirstName = "Gym", LastName = "Admin", PhoneNumber = "01000000000", EmailConfirmed = true };
        var createResult = await users.CreateAsync(admin, "Admin123!");
        if (!createResult.Succeeded)
            throw new InvalidOperationException($"Failed to create the default admin user: {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
    }

    if (!await users.IsInRoleAsync(admin, "Admin"))
    {
        var roleResult = await users.AddToRoleAsync(admin, "Admin");
        if (!roleResult.Succeeded)
            throw new InvalidOperationException($"Failed to assign the Admin role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
    }

    await GymDataSeeder.SeedAsync(db);
}

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
