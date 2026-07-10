using BibliotecaAPI.Models;

namespace BibliotecaAPI.DTOs
{
    public class CreateLivroDTO
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Autor { get; set; }
        public int Ano { get; set; }
        public bool Disponivel { get; set; }

    }
}
