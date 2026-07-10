using BibliotecaAPI.DTOs;
using BibliotecaAPI.Models;
using BibliotecaAPI.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers
{
    public class LivroController
    {
        private BibliotecaContext bibliotecaContext;
        private LivroService _livroService;

        public LivroController(BibliotecaContext bibliotecaContext)
        {
            this.bibliotecaContext = bibliotecaContext;
        }

        /*[HttpPost]
        public async Task<IActionResult> Adicionar([FromBody] CreateLivroDTO createLivroDTO)
        {
            await _livroService.Adicionar(createLivroDTO);

            return Created();
        }*/

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, CreateLivroDTO dto)
        {
            await _livroService.Atualizar(id, dto);

            return NoContent();
        }

        [HttpGet]
        public async Task<ICollection<Livro>> GetAll()
        {
            var livro = await _livroService.GetAll();
            return Ok(livro);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var livro = await _livroService.GetByIdAsync(id);
            return Ok(livro);
        }
    }
}
