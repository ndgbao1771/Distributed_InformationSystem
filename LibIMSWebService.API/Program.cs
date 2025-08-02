using Microsoft.EntityFrameworkCore;
using LibIMSWebService.Data;
using LibIMSWebService.Application.Interfaces;
using LibIMSWebService.Application.Services;
using StackExchange.Redis;
using Microsoft.Extensions.DependencyInjection;
using LibIMSWebService.API;
using System.Reflection;
using LibLMSWebService.Common.Configuration; 
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(cfg => {
    cfg.AddProfile<MappingProfile>();
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "LibIMS Web Service API",
        Version = "v1",
        Description = "RESTful API for LibIMS operations with user management"
    });
});

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
 



var libIMSConfig = builder.Configuration.GetSection("LibIMS").Get<LibIMSConfiguration>();
var redisConfig = libIMSConfig.Redis;

builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
{
    var options = ConfigurationOptions.Parse(redisConfig.ConnectionString);
    options.DefaultDatabase = redisConfig.DefaultDatabase;
    options.AbortOnConnectFail = false;
    options.ConnectRetry = 3;
    options.ConnectTimeout = 5000;
    options.SyncTimeout = 5000;

    return ConnectionMultiplexer.Connect(options);
});

// Register Redis services
builder.Services.AddScoped<IRedisService, RedisService>(); 
// Add distributed cache with structured config
 
 
// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAllOrigins");
app.UseAuthorization();
app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
} 

app.Run();