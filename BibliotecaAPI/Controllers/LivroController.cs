using BibliotecaAPI.DTOs;
using BibliotecaAPI.Models;
using BibliotecaAPI.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers
{
    [ApiController]
    [Route("controller")]
    public class LivroController : ControllerBase
    {
        private BibliotecaContext bibliotecaContext;
        private LivroService _livroService;

        public LivroController(BibliotecaContext bibliotecaContext, LivroService service)
        {
            this.bibliotecaContext = bibliotecaContext;
            _livroService = service;
        }

        /*[HttpPost]
        public async Task<IActionResult> Adicionar([FromBody] CreateLivroDTO createLivroDTO)
        {
            await _livroService.Adicionar(createLivroDTO);

            return Created();
        }*/

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id,[FromBody] CreateLivroDTO dto)
        {
            await _livroService.Atualizar(id, dto);

            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<Livro>>> GetAll()
        {
            var livro = await _livroService.GetAll();
            return Ok(livro);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LivroResponseDTO>> GetById(int id)
        {
            var livro = await _livroService.GetByIdAsync(id);
            return Ok(livro);
        }

        /*([HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateLivroDTO dto)
        {
            var livro = await _livroService.Atualizar(id, dto);
            return NoContent();
        }*/

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _livroService.Delete(id);
            return Ok();
        }

    }
}
