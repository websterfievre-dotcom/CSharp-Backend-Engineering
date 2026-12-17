using Dashboard.API.Controllers;
using Dashboard.API.Repository;
using Dashboard.API.Services;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<IDataRepository, DataRepository>();
builder.Services.AddSingleton<DataService>();
builder.Services.AddSwaggerGen();

builder.WebHost.UseUrls("http://localhost:5000");


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program { }
