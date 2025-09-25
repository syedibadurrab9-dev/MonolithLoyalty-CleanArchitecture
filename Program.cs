using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using MonolithLoyaltyAbstract.Application.Interfaces;
using MonolithLoyaltyAbstract.Application.Interfaces.Repositories;
using MonolithLoyaltyAbstract.Application.Services;
using MonolithLoyaltyAbstract.Application.Validators;
using MonolithLoyaltyAbstract.Infrastructure.Data;
using MonolithLoyaltyAbstract.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILoyaltyTokenRepository, LoyaltyTokenRepository>();
builder.Services.AddScoped<IWalletRepository, WalletRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddControllers();
// Modern FluentValidation integration
builder.Services.AddFluentValidationAutoValidation();       // Automatic server-side validation
builder.Services.AddFluentValidationClientsideAdapters();   // Optional: client-side adapters for MVC views

// Register all validators from assembly
builder.Services.AddValidatorsFromAssemblyContaining<UserDtoValidator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
