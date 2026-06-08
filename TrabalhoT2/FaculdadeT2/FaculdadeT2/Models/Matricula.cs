namespace FaculdadeT2.Models
{
    public class Matricula
    {
        public int MatriculaAluno { get; set; }

        public int CodigoDisciplina { get; set; }

        public double Nota1 { get; set; }

        public double Nota2 { get; set; }

        public Matricula(int matriculaAluno, int codigoDisciplina)
        {
            MatriculaAluno = matriculaAluno;
            CodigoDisciplina = codigoDisciplina;
            Nota1 = 0;
            Nota2 = 0;
        }

        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }
    }
}