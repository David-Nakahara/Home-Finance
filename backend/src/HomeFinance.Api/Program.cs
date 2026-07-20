using Microsoft.EntityFrameworkCore;
using HomeFinance.Infrastructure;
using HomeFinance.Application.Interfaces;
using HomeFinance.Infrastructure.Repositories;
using HomeFinance.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<HomeFinanceDbContext>(options =>
    options.UseSqlite("Data Source=homefinance.db"));

builder.Services.AddScoped<IPessoaRepository, PessoaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();

builder.Services.AddScoped<PessoaService>();
builder.Services.AddScoped<TransacaoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("PermitirFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();