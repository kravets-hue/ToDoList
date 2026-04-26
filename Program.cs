using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BlazorServer2.Components;
using BlazorServer2.Components.Account;
using BlazorServer2.Data;
using BlazorServer2.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Додаємо Blazor сервіси
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 3. Identity (з підтримкою Passkeys)
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3; // для Passkeys
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 4. Конфігурація cookie аутентифікації
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
});

// 5. РЕЄСТРАЦІЯ ВЛАСНИХ СЕРВІСІВ (ВСІ AddScoped ПОВИННІ БУТИ ТУТ, ДО builder.Build())
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<ITaskService, TaskService>();   

var app = builder.Build();

// 6. HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Аутентифікація та авторизація
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Додаткові endpoints Identity
app.MapAdditionalIdentityEndpoints();

// GET-ендпоінт для logout (щоб уникнути антифорджері)
app.MapGet("/Account/Logout", async (HttpContext context, SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    context.Response.Redirect("/");
});

// Створення бази даних при запуску
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();