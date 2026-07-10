using BibliotecaAPI.DTOs;

namespace BibliotecaAPI.Service
{
    public interface ILivroService
    {
        // Task Adicionar(CreateLivroDTO createLivroDTO);

        // Task Atualizar(int id,CreateLivroDTO createLivroDTO);

        Task<Models.Livro> GetByIdAsync(int id);

        Task<ICollection<Models.Livro>> GetAll();

        Task<Models.Livro> Atualizar(int id, CreateLivroDTO createLivroDTO);
    }
}
