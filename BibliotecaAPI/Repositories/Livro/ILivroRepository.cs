using BibliotecaAPI.DTOs;

namespace BibliotecaAPI.Repositories.Livro
{
    public interface ILivroRepository 
    {
        Task<Models.Livro?> GetByIdAsync(int id);

        Task Delete(Models.Livro livro);
        Task<ICollection<Models.Livro>> GetAll();

        // Atualiza a entidade (não persiste) — commit fica a cargo do UnitOfWork
        Task Update(Models.Livro livro);

        // Task<Models.Livro> Adicionar(CreateLivroDTO createLivroDTO);
    }
}
