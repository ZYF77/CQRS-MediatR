using Application;
using Domain.Interfaces;
using Infrastructure;
using Infrastructure.Persistence.Repositories;
using WebApplication1.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IUserRepository,UserRepository>();

var app = builder.Build();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An error occurred");
    });
});
app.UseMiddleware<GlobalExceptionMiddleware>(); //注册全局异常处理中间件

app.MapControllers();

app.Run();
