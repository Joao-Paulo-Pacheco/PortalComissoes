using Microsoft.EntityFrameworkCore;
using Portal.Application.AppServices.Dashboards;
using Portal.Application.AppServices.Invoices;
using Portal.Application.AppServices.Vendedores;
using Portal.Domain.Entities.Comissoes;
using Portal.Domain.Entities.Invoices;
using Portal.Domain.Entities.Vendedores;
using Portal.Infra.Data.Repository.Data;
using Portal.Infra.Data.Repository.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Portal Comissões", Version = "v1" });
});

string rootPath = builder.Environment.ContentRootPath;
string dbPath = Path.Combine(rootPath, "portal.db");
string connectionString = $"Data Source={dbPath}";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IAplicVendedor, AplicVendedor>();
builder.Services.AddScoped<IAplicInvoice, AplicInvoice>();
builder.Services.AddScoped<IRepVendedor, RepVendedor>();
builder.Services.AddScoped<IRepInvoice, RepInvoice>();
builder.Services.AddScoped<IRepComissao, RepComissao>();
builder.Services.AddScoped<IAplicDashboard, AplicDashboard>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// API controllers
app.MapControllers();

// MVC default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();