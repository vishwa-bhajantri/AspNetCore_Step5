using Project_Step5.Extensions;
using Project_Step5.Interfaces;
using Project_Step5.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//builder.Services.AddScoped<IUserService, UserService>();
builder.Services.DIExtension();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCustomMiddleware();

app.MapControllers();

app.Run();
