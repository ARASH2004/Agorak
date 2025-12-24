using Application.Houses;
using Application.Shares;
using Application.Users;
using Application.Wallets;
using Contract.Houses;
using Contract.Shares;
using Contract.Users;
using Contract.Wallets;
using Infrustructure.PersistanceEf;
using Infrustructure.PersistanceEf.Repos.Houses;
using Infrustructure.PersistanceEf.Repos.Shares;
using Infrustructure.PersistanceEf.Repos.Users;
using Infrustructure.PersistanceEf.Repos.Wallets;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Parbad.Builder;
using Parbad.Gateway.ParbadVirtual;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using UserPresentation.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("AjorakConectionString"));
});

// Repositories
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IHouseRepo, HousRepo>();
builder.Services.AddScoped<IWalletRepo, WalletRepo>();
builder.Services.AddScoped<IshareRepo, ShareRepo>();

// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IHousService, HousService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<IShareService, ShareService>();
builder.Services.AddScoped<JWTService>();
builder.Services.AddSingleton<JwtSecurityTokenHandler>();

// 🔹 REST API only
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AddressBook API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your JWT token."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// JWT Authentication
string key = builder.Configuration["jwt:key"];
var KeyBytes = Encoding.ASCII.GetBytes(key);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(KeyBytes),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
    };
});

// CORS
var AllowAll = "_AllowAll";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowAll, policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Parbad
builder.Services.AddParbad()
       .ConfigureGateways(gateways =>
       {
           gateways.AddParbadVirtual()
                   .WithOptions(options => options.GatewayPath = "/virtual");
       })
       .ConfigureHttpContext(httpContext => httpContext.UseDefaultAspNetCore())
       .ConfigureStorage(storage => storage.UseMemoryCache());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(AllowAll);
app.UseAuthentication();
app.UseAuthorization();

// 🔹 REST API routing only
app.MapControllers();

app.Run();
