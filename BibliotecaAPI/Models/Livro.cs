namespace BibliotecaAPI.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Autor { get; set; }
        public int Ano { get; set; }
        public bool Disponivel { get; set; }

        public Livro() { }
        public Livro(int id,string titulo, string descricao, string autor, int ano, bool disponivel) {

            Id = id;
            Titulo = titulo;
            Descricao = descricao;
            Autor = autor;
            Ano = ano;
            Disponivel = disponivel;
        }
    }
}
