using BibliotecaAPI.DTOs;

namespace BibliotecaAPI.Repositories.Livro
{
    public interface ILivroRepository 
    {
        Task<Models.Livro?> GetByIdAsync(int id);

        Task<ICollection<Models.Livro?>> GetAll();

        Task<Models.Livro> Atualizar(int id, CreateLivroDTO createLivroDTO);

        // Task<Models.Livro> Adicionar(CreateLivroDTO createLivroDTO);
    }
}
