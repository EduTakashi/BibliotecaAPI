using BibliotecaAPI.DTOs;

namespace BibliotecaAPI.Repositories.Livro
{
    public interface ILivroRepository 
    {
        Task<LivroResponseDTO> GetByIdAsync(int id);

        Task<ICollection<Models.Livro?>> GetAll();

        // Atualiza a entidade (não persiste) — commit fica a cargo do UnitOfWork
        Task Update(Models.Livro livro);

        // Task<Models.Livro> Adicionar(CreateLivroDTO createLivroDTO);
    }
}
