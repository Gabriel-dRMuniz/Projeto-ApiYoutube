using Microsoft.EntityFrameworkCore;
using Youtube.Context;

var builder = WebApplication.CreateBuilder(args);



// DbContext
builder.Services.AddDbContext<YoutubeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao")));

// Controllers
builder.Services.AddControllers();

// Habilitar CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativar Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mini YouTube API v1");
        c.RoutePrefix = string.Empty; // Abre direto em http://localhost:5027/
    });
}

app.UseCors();

app.MapControllers();

app.Run();
