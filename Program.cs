using WebApplication2.Repository;
using WebApplication2.Service;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IRepository, Repository>(); 
builder.Services.AddScoped<IService, Service>(); 

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();