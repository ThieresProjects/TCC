using Microsoft.AspNetCore.Mvc;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Interfaces;

namespace SistemaPedidos.Monolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoRepository _repository;

        public ProdutosController(IProdutoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetAll()
        {
            var produtos = await _repository.GetAllAsync();
            return Ok(produtos);
        }

        [HttpGet("disponiveis")]
        public async Task<ActionResult<IEnumerable<Produto>>> GetDisponiveis()
        {
            var produtos = await _repository.GetDisponiveisAsync();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetById(int id)
        {
            var produto = await _repository.GetByIdAsync(id);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult<Produto>> Create(Produto produto)
        {
            var criado = await _repository.AddAsync(produto);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Produto produto)
        {
            if (id != produto.Id) return BadRequest();
            await _repository.UpdateAsync(produto);
            return NoContent();
        }
    }
}
