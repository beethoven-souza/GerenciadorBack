using Microsoft.EntityFrameworkCore;
using TarefasApi.Data;
using TarefasApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adicionar Injeção de Dependência do Repositório
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();

// Habilitar CORS (Crucial para o Angular acessar a API)
builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAngular",
      builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAngular", policy =>
  {
    policy.WithOrigins("http://localhost:4200") // Permite apenas o seu Angular
          .AllowAnyMethod()                     // Permite GET, POST, PUT, DELETE
          .AllowAnyHeader();                    // Permite qualquer cabeçalho
  });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}
app.UseCors("AllowAngular");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
