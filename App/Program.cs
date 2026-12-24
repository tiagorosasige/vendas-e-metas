using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;
using VendaERP.Core.Security;

var builder = WebApplication.CreateBuilder(args);


// Conexão usada só no seu computador. Ela fica no appsettings.Local.json, que o Git ignora e que não vai
// para o servidor. No servidor a conexão vem da licença de quem abriu o app.
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

// Uma conexão por licença. O DBAccess de cada requisição recebe o banco da licença que está na sessão.
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ConexoesPorLicenca>();
builder.Services.AddSingleton<VisualDoParceiro>();
builder.Services.AddScoped(servicos => new DBAccess(LicencaMiddleware.BancoAtual(servicos.GetRequiredService<IHttpContextAccessor>().HttpContext)));

// Add services to the container.
// Todo envio que não seja GET precisa do código antifalsificação que os formulários do app carregam.
builder.Services.AddControllersWithViews(opcoes =>
{
    opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Campo de valor aceita "1.234,56".
    opcoes.ModelBinderProviders.Insert(0, new NumeroBrasileiroBinderProvider());
});

// Só em desenvolvimento: deixa ver as telas com formulário no navegador de dentro do VS Code
if (builder.Environment.IsDevelopment())
    builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);

// Dados do painel: o padrão é o ERP. Exemplo só em desenvolvimento, com DADOS_DE_EXEMPLO=1
var modoExemplo = App.Regras.FonteDeDados.UsarExemplo(builder.Environment.IsDevelopment(),
    Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO"));
if (modoExemplo)
{
    builder.Services.AddSingleton<App.Repositorios.IVendasRepositorio, App.Repositorios.VendasRepositorioExemplo>();
    builder.Services.AddSingleton<App.Repositorios.IMetasRepositorio, App.Repositorios.MetasRepositorioExemplo>();
}
else
{
    // Usam o DBAccess da requisição, que é o banco da licença de quem abriu.
    builder.Services.AddScoped<App.Repositorios.IVendasRepositorio, App.Repositorios.VendasRepositorioErp>();
    builder.Services.AddScoped<App.Repositorios.IMetasRepositorio, App.Repositorios.MetasRepositorioMongo>();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseMiddleware<CabecalhosDeSeguranca>();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Precisa ficar antes do UseRouting: é aqui que a requisição ganha a licença, ou vira a tela de aviso.
// Só com DADOS_DE_EXEMPLO=1, em desenvolvimento, o app abre sem licença: nesse modo nada vai ao banco.
if (!modoExemplo)
    app.UseMiddleware<LicencaMiddleware>();

app.UseRouting();

app.UseAuthorization();

// Sem licença não há sessão, e o site.js pergunta por ela antes de enviar um formulário.
if (modoExemplo)
    app.MapGet("/Licenca/Sessao", () => Results.NoContent());

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Painel}/{action=Index}/{id?}");

await app.RunAsync();
