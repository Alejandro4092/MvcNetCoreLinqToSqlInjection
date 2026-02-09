using MvcNetCoreLinqToSqlInjection.Models;
using MvcNetCoreLinqToSqlInjection.Respositories;

var builder = WebApplication.CreateBuilder(args);
//Nota ñps repos suelen ir como Transient
builder.Services.AddTransient<IRepositoryDoctores, RepositoryDoctoresOracle>();
//builder.Services.AddTransient<IRepositoryDoctores, RepositoryDoctoresSQLServer>();


Coche car = new Coche();
car.Marca = "PONTIAC";
car.Modelo = "FIREBIRD";
car.Imagen = "bugati.jpg";
car.Velocidad = 0;
car.VelocidadMaxima = 280;
builder.Services.AddSingleton<ICoche, Coche>(x => car);




// Add services to the container.
builder.Services.AddControllersWithViews();
//Resolvemos el servicio Coche para la inyeccion
//builder.Services.AddTransient<Coche>();
//builder.Services.AddSingleton<Coche>();
//builder.Services.AddSingleton<ICoche,Coche>();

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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
