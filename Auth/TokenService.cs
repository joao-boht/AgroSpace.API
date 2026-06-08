using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgroSpace.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace AgroSpace.API.Auth
{
    
    public class TokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

       
        public string GerarToken(Produtor produtor)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            string secretKey = jwtSettings["SecretKey"]
                ?? throw new InvalidOperationException("JWT SecretKey nao configurado");
            string issuer = jwtSettings["Issuer"] ?? "AgroSpace.API";
            string audience = jwtSettings["Audience"] ?? "AgroSpace.Clients";
            int expiracaoMinutos = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, produtor.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, produtor.Email),
                new Claim(JwtRegisteredClaimNames.Name, produtor.Nome),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("produtorId", produtor.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiracaoMinutos),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public DateTime ObterExpiracao()
        {
            int expiracaoMinutos = int.Parse(
                _configuration["JwtSettings:ExpirationMinutes"] ?? "60");
            return DateTime.UtcNow.AddMinutes(expiracaoMinutos);
        }
    }
}
