using CentrumRehabilitacjiFULL.Components;
using CentrumRehabilitacjiFULL.Services;

var builder = WebApplication.CreateBuilder(args);

// dodajemy blazora w trybie interactive server zeby przyciski i formularze dzialaly
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// nasz serwis do danych - rejestrujemy jako singleton zeby cala apka korzystala z tej samej listy
builder.Services.AddSingleton<FizjoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// jak ktos wpisze zly adres to rzucamy na nasza podstrone not-found
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
