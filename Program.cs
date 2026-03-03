using Microsoft.EntityFrameworkCore;
using HeladeriaWeb.Data;
using HeladeriaWeb.Models;
using HeladeriaWeb.Services;

var builder = WebApplication.CreateBuilder(args);

//Configuracion de la base de datos (Local vs Railway)
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
string connectionString;

if (string.IsNullOrEmpty(databaseUrl))
{
    //Uso de la conexion local
    connectionString = builder.Configuration.GetConnectionString("DefaultConnetion");
}
else
{
    //Conversion de la URL de Railway al formato que entiende Npgsql
    var uri = new Uri(databaseUrl);
    var db = uri.AbsolutePath.Trim('/');
    var user = uri.UserInfo.Split(':')[0];
    var passwd = uri.UserInfo.Split(':')[1];
    var port = uri.Port;
    var host = uri.Host;

    connectionString = $"Host={host};Port={port};Database={db};Username={user};Password={passwd};SSL Mode=Require;Trust Server Certificate=true";
}

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));

//Usamos 'AddScoped' para que se cree un builder nuevo por cada peticion HTTP
builder.Services.AddScoped<IOrderBuilder, OrderBuilder>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
