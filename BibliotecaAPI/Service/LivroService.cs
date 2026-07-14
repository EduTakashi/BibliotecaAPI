using BibliotecaAPI.DTOs;
using BibliotecaAPI.Models;
using BibliotecaAPI.Repositories.Livro;
using BibliotecaAPI.UnitOfWork;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Service
{
    public class LivroService : ILivroService
    {
        private ILivroRepository repository;
        private IUnitOfWork unitOfWork;

        public LivroService(ILivroRepository livroRepository, IUnitOfWork unitOfWork)
        {
            repository = livroRepository;
            this.unitOfWork = unitOfWork;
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

        public async Task Atualizar(int id,CreateLivroDTO dto)
        {
            var livro = await GetByIdAsync(id);

            if (livro == null)
            {
                throw new KeyNotFoundException($"Livro com id {id} não encontrado.");
            }

            // Atualiza as propriedades do livro com os valores do DTO
            livro.Titulo = dto.Titulo;
            livro.Descricao = dto.Descricao;
            livro.Autor = dto.Autor;
            livro.Ano = dto.Ano;
            livro.Disponivel = dto.Disponivel;

            await repository.Update(livro);
            await unitOfWork.Commit();
        }

        public async Task<LivroResponseDTO> GetByIdAsync(int id)
        {
            return await repository.GetByIdAsync(id);
           
        }

        public async Task<ICollection<Livro>> GetAll()
        {
            return await repository.GetAll();
        }
    }
}
