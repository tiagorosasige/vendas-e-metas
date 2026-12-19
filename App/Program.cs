using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Só em desenvolvimento: deixa ver as telas com formulário no navegador de dentro do VS Code
if (builder.Environment.IsDevelopment())
    builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);

// Dados do painel: o padrão é o ERP. Exemplo só em desenvolvimento, com DADOS_DE_EXEMPLO=1
if (App.Regras.FonteDeDados.UsarExemplo(builder.Environment.IsDevelopment(),
        Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO")))
{
    builder.Services.AddSingleton<App.Repositorios.IVendasRepositorio, App.Repositorios.VendasRepositorioExemplo>();
    builder.Services.AddSingleton<App.Repositorios.IMetasRepositorio, App.Repositorios.MetasRepositorioExemplo>();
}
else
{
    builder.Services.AddSingleton<App.Repositorios.IVendasRepositorio, App.Repositorios.VendasRepositorioErp>();
    builder.Services.AddSingleton<App.Repositorios.IMetasRepositorio, App.Repositorios.MetasRepositorioMongo>();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Painel}/{action=Index}/{id?}");

app.Run();
