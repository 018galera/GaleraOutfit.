using GaleraOutfit.Data;
using GaleraOutfit.Models;
using GaleraOutfit.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GaleraOutfit.Hubs;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");

// ======================= CONFIGURAÇÃO DO BANCO DE DADOS =======================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ======================= CONFIGURAÇÃO DO IDENTITY =======================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;

    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ======================= CONFIGURAÇÃO DO COOKIE DE AUTENTICAÇÃO =======================
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.LoginPath = "/Auth/EscolherLogin";
    options.LogoutPath = "/Auth/Sair";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.SlidingExpiration = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// ======================= CONFIGURAÇÃO DA SESSÃO =======================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ======================= SERVIÇOS DO PROJETO =======================
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<PontosService>();
builder.Services.AddScoped<RoletaService>();
builder.Services.AddSignalR();

// ======================= SERVIÇO DA VIACEP =======================
// Adiciona o serviço HTTP Client para o ViaCepService
builder.Services.AddHttpClient<ViaCepService>();

// ======================= BUILD DA APLICAÇÃO =======================
var app = builder.Build();

// ======================= CONFIGURAÇÃO DO PIPELINE =======================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection(); // Descomente se quiser forçar HTTPS
app.UseStaticFiles();

app.UseRouting();

// IMPORTANTE: A ORDEM IMPORTA!
app.UseAuthentication();
app.UseAuthorization();
app.UseSession(); // <- SESSÃO HABILITADA

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ======================= SEED INICIAL (CRIAÇÃO DE DADOS PADRÃO) =======================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = { "Cliente", "Funcionario", "Admin" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await SeedData.Inicializar(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erro ao executar o SeedData");
    }
}

// ======================= SIGNALR HUB =======================
app.MapHub<ChatHub>("/chathub");

app.Run();