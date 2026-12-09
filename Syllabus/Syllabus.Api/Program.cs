using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Syllabus.Api;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Session", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        Name = "Authorization",
        In = ParameterLocation.Header,
        Description = "Wpisz: Session {identyfikator sesji}"
    });

    options.OperationFilter<SessionAuthorizeOperationFilter>();
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:8888")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<SyllabusDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseCors("Frontend");
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<SessionAuthorizationMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
