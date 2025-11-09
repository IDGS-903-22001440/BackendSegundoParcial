using Microsoft.EntityFrameworkCore;
using SegundoParcial.Data;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor
builder.Services.AddControllers();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("https://hilarious-pudding-3d8287.netlify.app") // URL de tu frontend
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Agregar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Conexión a la base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection"))
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (dbContext.Database.IsRelational())
    {
         dbContext.Database.Migrate();
    }
}

// Middleware de Swagger (solo en desarrollo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware HTTPS
app.UseHttpsRedirection();

// Activar CORS antes de `UseAuthorization`
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();