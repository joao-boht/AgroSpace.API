using System.Text;
using AgroSpace.API.Auth;
using AgroSpace.API.Data;
using AgroSpace.API.Middleware;
using AgroSpace.API.Repositories.Implementations;
using AgroSpace.API.Repositories.Interfaces;
using AgroSpace.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgroSpace API",
        Version = "v1",
        Description = "API da Global Solution - Monitoramento Agricola por Satelite",
        Contact = new OpenApiContact
        {
            Name = "Joao Boht - RM 558690",
            Email = "[email protected]"
        }
    });

    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Insira o token JWT no formato: Bearer {seu_token_aqui}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});


var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey nao configurado");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddAuthorization();


var connString = builder.Configuration.GetConnectionString("SqliteDb")
    ?? "Data Source=agrospace.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connString));


builder.Services.AddScoped<IProdutorRepository, ProdutorRepository>();
builder.Services.AddScoped<IFazendaRepository, FazendaRepository>();
builder.Services.AddScoped<IAlertaRepository, AlertaRepository>();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<GeradorAlertasService>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodos", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});


var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    AppDbContext.SeedDados(db, logger);
}


app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AgroSpace API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("PermitirTodos");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.MapGet("/", () => new
{
    aplicacao = "AgroSpace API",
    versao = "1.0.0",
    aluno = "Joao Boht",
    rm = "558690",
    documentacao = "/swagger",
    repo = "https://github.com/joaoboht/agrospace-api"
});

app.Run();
