using ProyectoFacturacion_392025_PII.Data;
using ProyectoFacturacion_392025_PII.Data;
using ProyectoFacturacion_392025_PII.Domain;
using ProyectoFacturacion_392025_PII.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IArticleServices, ArticleServices>();
builder.Services.AddScoped<IBudgetServices, BudgetServices>();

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
