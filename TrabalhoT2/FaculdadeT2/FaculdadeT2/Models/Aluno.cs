namespace FaculdadeT2.Models
{
    public class Aluno
    {
        public int Matricula { get; set; }

        public string Nome { get; set; } = "";

        public int Idade { get; set; }

        public Aluno(int matricula, string nome, int idade)
        {
            Matricula = matricula;
            Nome = nome;
            Idade = idade;
        }
    }
}