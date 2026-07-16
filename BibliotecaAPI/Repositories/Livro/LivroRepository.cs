
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Repositories.Livro
{
    public class LivroRepository : ILivroRepository
    {
        private BibliotecaContext _context;
        public LivroRepository(BibliotecaContext context) {
            _context = context;
        }

        public async Task<Models.Livro?> GetByIdAsync(int id)
        {
            return await _context.Livros.FindAsync(id);
        }

        public async Task<ICollection<Models.Livro>> GetAll()
        {
            return await _context.Livros.ToListAsync();
        }

        public Task Update(Models.Livro livro)
        {
            _context.Livros.Update(livro);
            return Task.CompletedTask;
        }

        public Task Delete(Models.Livro livro)
        {
            _context.Livros.Remove(livro);
            return Task.CompletedTask;
        }

        /*public async Task<Models.Livro> Adicionar( createdLivroDTO)
        {
            return await _context.Livros.Add();
        }*/

    }
}
