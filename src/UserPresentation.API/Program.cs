using Application.Houses;
using Application.Shares;
using Application.Users;
using Application.Wallets;
using Contract.Hauses;
using Contract.Houses;
using Contract.Shares;
using Contract.Users;
using Contract.Wallets;
using Infrustructure.PersistanceEf.Repos.Houses;
using Infrustructure.PersistanceEf.Repos.Shares;
using Infrustructure.PersistanceEf.Repos.Users;
using Infrustructure.PersistanceEf.Repos.Wallets;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IHouseRepo,HousRepo>();
builder.Services.AddScoped<IWalletRepo,WalletRepo>();
builder.Services.AddScoped<IshareRepo, ShareRepo>();

builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IHousService,HousService>();
builder.Services.AddScoped<IWalletService,WalletService>();
builder.Services.AddScoped<IShareService,ShareService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
