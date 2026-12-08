using SocialMediaApp.Persistencia.Servicios;
using SocialMediaApp.Persistencia.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.Preserve;
    });
//llamar al metodo que inyecta nuestras dependencias
InyectarDependencias.ConfiguracionServicios(builder.Services);

var connectionString = builder.Configuration.GetConnectionString("SocialMediaDB")
    ?? "Data Source=SocialMediaDB.db";
var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(sqliteConnection.DataSource) && sqliteConnection.DataSource != ":memory:")
{
    sqliteConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqliteConnection.DataSource);
}
builder.Services.AddDbContext<SocialMediaDBContext>(
    options => options.UseSqlite(sqliteConnection.ToString())
    );

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});



var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SocialMediaDBContext>();
    await db.Database.EnsureCreatedAsync();

    var demoUserExists = await db.Usuarios.AnyAsync(user =>
        user.NombreUsuario == "demo" || user.Email == "demo@socialmedia.local");
    if (!demoUserExists)
    {
        db.Usuarios.Add(new Usuario
        {
            NombreUsuario = "demo",
            Email = "demo@socialmedia.local",
            Contraseña = "Demo123!",
            Biografia = "Cuenta de demostración de SocialMediaApp",
            EsPremium = false,
            FechaRegistro = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }
}

app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();