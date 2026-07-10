using BibliotecaAPI.Models;

namespace BibliotecaAPI.DTOs
{
    public class LivroResponseDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Autor { get; set; }
        public int Ano { get; set; }
        public bool Disponivel { get; set; }

        public LivroResponseDTO(Livro livro)
        {
            Id = livro.Id;
            Titulo = livro.Titulo;
            Descricao = livro.Descricao;
            Autor = livro.Autor;
            Ano = livro.Ano;
            Disponivel = livro.Disponivel;
        }
    }
}
