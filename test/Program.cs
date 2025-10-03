using test.AllServices.CommonServices.Domain.Config;
using Microsoft.EntityFrameworkCore;
using test.AllServices.UserService.Domain.Exceptions;
using test.AllServices.UserService.Domain.Interfaces;
using test.AllServices.UserService.Infrastructure.Data.Config;
using test.AllServices.UserService.Infrastructure.Data.Repository;
using test.DBContext;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
IServiceCollection serviceCollection = builder.Services.AddDbContext<DBTestProject>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.MyAddAuthentication(builder.Configuration, Setting.cookieOptionList);
builder.Services.MyAddAuthorization();



Setting.cookieOptionList = builder.Configuration.GetSection("CookieOptionList").Get<CookieOptionList>();
Setting.jwtConfig = builder.Configuration.GetSection("JwtSettings").Get<JwtConfig>();
Setting.encryptKeys = builder.Configuration.GetSection("AES").Get<EncryptionKey>();
Setting.RefreshTokenKey = builder.Configuration.GetValue<string>("RefreshTokenKey");
Setting.Domain = builder.Configuration.GetValue<string>("Domain");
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
