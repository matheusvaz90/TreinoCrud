using CrudApi.Data;
using CrudApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PessoasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<InfoPessoa>>> Get()
        {
            var lista = await _context.InfoPessoas.ToListAsync();
            return Ok(lista);
        }

        [HttpPost]
        public async Task<ActionResult<InfoPessoa>> Post(InfoPessoa pessoa)
        {
            _context.InfoPessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = pessoa.Id }, pessoa);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InfoPessoa>> Get(int id)
        {
            var listaId = await _context.InfoPessoas.FirstOrDefaultAsync(p => p.Id == id);
            return Ok(listaId);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InfoPessoa>> Put(int id, InfoPessoa pessoa)
        {
            var listaPut = await _context.InfoPessoas.FirstOrDefaultAsync(p => p.Id == id);

            if (listaPut == null)
            {
                return NotFound();
            }
            listaPut.Nome = pessoa.Nome;
            listaPut.DataDeNascimento = pessoa.DataDeNascimento;
            listaPut.Sexo = pessoa.Sexo;
            listaPut.Profissao = pessoa.Profissao;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var pessoa = await _context.InfoPessoas.FirstOrDefaultAsync(p => p.Id == id);
            if (pessoa == null) return NotFound();

            _context.InfoPessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}