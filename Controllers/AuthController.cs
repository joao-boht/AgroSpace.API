using System.Threading.Tasks;
using AgroSpace.API.Auth;
using AgroSpace.API.Exceptions;
using AgroSpace.API.Models;
using AgroSpace.API.Models.DTOs;
using AgroSpace.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgroSpace.API.Controllers
{
    
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IProdutorRepository _produtorRepo;
        private readonly TokenService _tokenService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IProdutorRepository produtorRepo,
                              TokenService tokenService,
                              ILogger<AuthController> logger)
        {
            _produtorRepo = produtorRepo;
            _tokenService = tokenService;
            _logger = logger;
        }

        
        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastroRequestDto dto)
        {
            
            if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length < 3)
                throw new ValidacaoException("Nome deve ter no minimo 3 caracteres");

            if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains("@"))
                throw new ValidacaoException("Email invalido");

            if (string.IsNullOrWhiteSpace(dto.Senha) || dto.Senha.Length < 8)
                throw new ValidacaoException("Senha deve ter no minimo 8 caracteres");

            
            if (await _produtorRepo.EmailExisteAsync(dto.Email))
                throw new ConflitoException($"Email '{dto.Email}' ja esta cadastrado");

          
            string senhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha, workFactor: 11);

            var produtor = new Produtor(dto.Nome, dto.Email, senhaHash);
            await _produtorRepo.InserirAsync(produtor);

            string token = _tokenService.GerarToken(produtor);

            var resposta = new AuthResponseDto
            {
                Token = token,
                Nome = produtor.Nome,
                Email = produtor.Email,
                ProdutorId = produtor.Id,
                ExpiraEm = _tokenService.ObterExpiracao()
            };

            _logger.LogInformation("Novo produtor cadastrado: {Email}", produtor.Email);
            return Created($"/api/produtores/{produtor.Id}", resposta);
        }

      
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
                throw new ValidacaoException("Email e senha sao obrigatorios");

            var produtor = await _produtorRepo.ObterPorEmailAsync(dto.Email);
            if (produtor == null)
                throw new AutenticacaoException("Email ou senha incorretos");

            bool senhaCorreta = BCrypt.Net.BCrypt.Verify(dto.Senha, produtor.SenhaHash);
            if (!senhaCorreta)
                throw new AutenticacaoException("Email ou senha incorretos");

            produtor.UltimoLogin = System.DateTime.UtcNow;
            await _produtorRepo.AtualizarAsync(produtor);

            string token = _tokenService.GerarToken(produtor);

            var resposta = new AuthResponseDto
            {
                Token = token,
                Nome = produtor.Nome,
                Email = produtor.Email,
                ProdutorId = produtor.Id,
                ExpiraEm = _tokenService.ObterExpiracao()
            };

            _logger.LogInformation("Login bem-sucedido: {Email}", produtor.Email);
            return Ok(resposta);
        }
    }
}
