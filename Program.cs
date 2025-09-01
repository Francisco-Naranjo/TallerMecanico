using Microsoft.EntityFrameworkCore;
using TallerMecanico.Data;

var builder = WebApplication.CreateBuilder(args);
var cn = builder.Configuration.GetConnectionString("cn")
?? throw new InvalidOperationException("No existe la referencia a la conexion");

builder.Services.AddDbContext<DatosDbContext>(opciones => opciones.UseSqlServer(cn));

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
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
