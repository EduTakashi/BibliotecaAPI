using BibliotecaAPI.DTOs;
using BibliotecaAPI.Models;
using BibliotecaAPI.Repositories.Livro;
using BibliotecaAPI.UnitOfWork;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Service
{
    public class LivroService : ILivroService
    {
        private readonly     repository;
        private IUnitOfWork unitOfWork;

        public LivroService(ILivroRepository livroRepository)
        {
            repository = livroRepository;
        }

        /*public async Task Adicionar(CreateLivroDTO createLivroDTO) {
            Livro livro = new Livro
            {
                Titulo = createLivroDTO.Titulo,
                Descricao = createLivroDTO.Descricao,
                Autor = createLivroDTO.Autor,
                Ano = createLivroDTO.Ano,
                Disponivel = createLivroDTO.Disponivel
            };

            await repository.Adicionar(new CreateLivroDTO(livro));
        }*/

        public async Task Atualizar(int id,CreateLivroDTO paraAtualizar)
        {
            var Livro = repository.atua
        }

        public async Task<Livro> GetByIdAsync(int id)
        {
            return await repository.GetByIdAsync(id);
           
        }

        public async Task<ICollection<Livro>> GetAll()
        {
            return await repository.GetAll();
        }
    }
}
