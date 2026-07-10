
using BibliotecaAPI.DTOs;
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

        public async Task<Models.Livro> Atualizar(int id, CreateLivroDTO dto)
        {
            return await _context.Livros.At
        }

        /*public async Task<Models.Livro> Adicionar( createdLivroDTO)
        {
            return await _context.Livros.Add();
        }*/

    }
}
