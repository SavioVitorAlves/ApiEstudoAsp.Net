using APIEstudo.API.Back.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using APIEstudo.API.Back.Feateres.Produto.CriarProduto;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<CriarProdutoService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=DataBase.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
