using System.Security.Claims;
using System.Threading.Tasks;
using AgroSpace.API.Exceptions;
using AgroSpace.API.Models;
using AgroSpace.API.Models.DTOs;
using AgroSpace.API.Repositories.Interfaces;
using AgroSpace.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroSpace.API.Controllers
{
    
    [ApiController]
    [Route("api/fazendas")]
    [Authorize]
    public class FazendaController : ControllerBase
    {
        private readonly IFazendaRepository _fazendaRepo;
        private readonly ILogger<FazendaController> _logger;

        public FazendaController(IFazendaRepository fazendaRepo,
                                 ILogger<FazendaController> logger)
        {
            _fazendaRepo = fazendaRepo;
            _logger = logger;
        }

       
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            int produtorId = ObterProdutorIdDoToken();
            var fazendas = await _fazendaRepo.ObterPorProdutorAsync(produtorId);

           
            var resposta = new List<FazendaResponseDto>();
            foreach (var f in fazendas)
            {
                resposta.Add(new FazendaResponseDto
                {
                    Id = f.Id,
                    Nome = f.Nome,
                    Latitude = f.Latitude,
                    Longitude = f.Longitude,
                    AreaHectares = f.AreaHectares,
                    CulturaId = f.CulturaId,
                    NomeCultura = CulturaFactory.ObterNome(f.CulturaId),
                    DataCadastro = f.DataCadastro,
                    Ativa = f.Ativa
                });
            }

            return Ok(resposta);
        }

      
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var fazenda = await _fazendaRepo.ObterPorIdAsync(id);
            if (fazenda == null)
                throw new RecursoNaoEncontradoException("Fazenda", id);

        
            int produtorId = ObterProdutorIdDoToken();
            if (fazenda.ProdutorId != produtorId)
                throw new AutenticacaoException("Voce nao tem permissao para acessar esta fazenda");

            return Ok(new FazendaResponseDto
            {
                Id = fazenda.Id,
                Nome = fazenda.Nome,
                Latitude = fazenda.Latitude,
                Longitude = fazenda.Longitude,
                AreaHectares = fazenda.AreaHectares,
                CulturaId = fazenda.CulturaId,
                NomeCultura = CulturaFactory.ObterNome(fazenda.CulturaId),
                DataCadastro = fazenda.DataCadastro,
                Ativa = fazenda.Ativa
            });
        }

        
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] FazendaCreateDto dto)
        {
            int produtorId = ObterProdutorIdDoToken();


            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ValidacaoException("Nome da fazenda obrigatorio");

            if (dto.AreaHectares <= 0)
                throw new ValidacaoException("Area deve ser maior que zero");

            
            CulturaFactory.Criar(dto.CulturaId);

            var fazenda = new Fazenda(produtorId, dto.Nome, dto.Latitude, dto.Longitude,
                                       dto.AreaHectares, dto.CulturaId);

            await _fazendaRepo.InserirAsync(fazenda);

            return CreatedAtAction(nameof(ObterPorId), new { id = fazenda.Id }, new FazendaResponseDto
            {
                Id = fazenda.Id,
                Nome = fazenda.Nome,
                Latitude = fazenda.Latitude,
                Longitude = fazenda.Longitude,
                AreaHectares = fazenda.AreaHectares,
                CulturaId = fazenda.CulturaId,
                NomeCultura = CulturaFactory.ObterNome(fazenda.CulturaId),
                DataCadastro = fazenda.DataCadastro,
                Ativa = fazenda.Ativa
            });
        }

        
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] FazendaCreateDto dto)
        {
            var fazenda = await _fazendaRepo.ObterPorIdAsync(id);
            if (fazenda == null)
                throw new RecursoNaoEncontradoException("Fazenda", id);

            int produtorId = ObterProdutorIdDoToken();
            if (fazenda.ProdutorId != produtorId)
                throw new AutenticacaoException("Sem permissao");

            fazenda.Nome = dto.Nome;
            fazenda.Latitude = dto.Latitude;
            fazenda.Longitude = dto.Longitude;
            fazenda.AreaHectares = dto.AreaHectares;
            fazenda.CulturaId = dto.CulturaId;

            await _fazendaRepo.AtualizarAsync(fazenda);
            return NoContent();
        }

       
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remover(int id)
        {
            var fazenda = await _fazendaRepo.ObterPorIdAsync(id);
            if (fazenda == null)
                throw new RecursoNaoEncontradoException("Fazenda", id);

            int produtorId = ObterProdutorIdDoToken();
            if (fazenda.ProdutorId != produtorId)
                throw new AutenticacaoException("Sem permissao");

            await _fazendaRepo.RemoverAsync(id);
            return NoContent();
        }

        
        private int ObterProdutorIdDoToken()
        {
            string? claim = User.FindFirstValue("produtorId");
            if (string.IsNullOrEmpty(claim) || !int.TryParse(claim, out int id))
                throw new AutenticacaoException("Token invalido");
            return id;
        }
    }
}
