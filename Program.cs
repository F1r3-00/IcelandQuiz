using IcelandQ.Services;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Servizio quiz
builder.Services.AddSingleton<QuizService>();

// Cache per le sessioni
builder.Services.AddDistributedMemoryCache();

// Configurazione sessioni
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Configurazione proxy HTTPS di Render
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    // Da utilizzare perché Render può usare proxy con IP variabili.
    // L'applicazione deve essere raggiungibile soltanto
    // attraverso il proxy della piattaforma.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// Riconoscimento delle informazioni inviate dal proxy
app.UseForwardedHeaders();

// Gestione degli errori e sicurezza
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// HTTPS
app.UseHttpsRedirection();

// Routing
app.UseRouting();

// Sessioni
app.UseSession();

// Autorizzazione
app.UseAuthorization();

// File statici
app.MapStaticAssets();

// Routing MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
