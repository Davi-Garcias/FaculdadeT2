namespace FaculdadeT2.Models
{
    public class Disciplina
    {
        public int Codigo { get; set; }

        public string Nome { get; set; } = "";

        public double NotaMinima { get; set; }

        public Disciplina(int codigo, string nome, double notaMinima)
        {
            Codigo = codigo;
            Nome = nome;
            NotaMinima = notaMinima;
        }
    }
}