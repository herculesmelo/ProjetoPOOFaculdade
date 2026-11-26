using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using MudEstoquePersistenciaDados.Components;
using MudEstoquePersistenciaDados.Data;
using MudEstoquePersistenciaDados.Services.Interfaces;
using MudEstoquePersistenciaDados.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Program.cs: antes de AddRazorComponents
// Fábrica de DbContext: um contexto curto por operação
builder.Services.AddDbContextFactory<EstoqueDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro dos serviços da aplicação para Injeção de Dependência
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IFornecedorService, FornecedorService>();

// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();