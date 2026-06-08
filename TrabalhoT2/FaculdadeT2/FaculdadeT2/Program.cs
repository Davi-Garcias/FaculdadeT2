using System.IO;
using FaculdadeT2.Models;
using FaculdadeT2.Estruturas;

namespace FaculdadeT2
{
    internal class Program
    {
        static ListaEncadeada<Aluno> alunos =
            new ListaEncadeada<Aluno>();

        static ListaEncadeada<Disciplina> disciplinas =
            new ListaEncadeada<Disciplina>();

        static ListaEncadeada<Matricula> matriculas =
            new ListaEncadeada<Matricula>();

        static void Main(string[] args)
        {
            CriarArquivosSeNaoExistirem();

            CarregarAlunos();
            CarregarDisciplinas();
            CarregarMatriculas();

            Menu();
        }

        static void Menu()
        {
            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine(" SISTEMA DE ALUNOS");
                Console.WriteLine("=================================");
                Console.WriteLine("1 - Consultar Alunos");
                Console.WriteLine("2 - Consultar Disciplinas");
                Console.WriteLine("3 - Consultar Alunos da Disciplina");
                Console.WriteLine("4 - Consultar Disciplinas do Aluno");
                Console.WriteLine("5 - Cadastrar Aluno");
                Console.WriteLine("6 - Cadastrar Disciplina");
                Console.WriteLine("7 - Matricular Aluno");
                Console.WriteLine("8 - Atribuir Nota");
                Console.WriteLine("9 - Salvar");
                Console.WriteLine("0 - Sair");

                Console.Write("\nOpção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                    opcao = -1;

                switch (opcao)
                {
                    case 1:
                        ConsultarAlunos();
                        break;

                    case 2:
                        ConsultarDisciplinas();
                        break;

                    case 3:
                        ConsultarAlunosDaDisciplina();
                        break;

                    case 4:
                        ConsultarDisciplinasDoAluno();
                        break;

                    case 5:
                        CadastrarAluno();
                        break;

                    case 6:
                        CadastrarDisciplina();
                        break;

                    case 7:
                        MatricularAluno();
                        break;

                    case 8:
                        AtribuirNota();
                        break;

                    case 9:
                        SalvarArquivos();

                        Console.WriteLine("\nDados salvos com sucesso.");
                        Console.ReadKey();
                        break;

                    case 0:
                        SalvarArquivos();
                        Console.WriteLine("\nDados salvos.");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcao != 0);
        }

        static void CriarArquivosSeNaoExistirem()
        {
            if (!File.Exists("Alunos.dat"))
                File.Create("Alunos.dat").Close();

            if (!File.Exists("Disciplinas.dat"))
                File.Create("Disciplinas.dat").Close();

            if (!File.Exists("Matriculas.dat"))
                File.Create("Matriculas.dat").Close();
        }

        static void CarregarAlunos()
        {
            using StreamReader leitor =
                new StreamReader("Alunos.dat");

            string linha;

            while ((linha = leitor.ReadLine()) != null)
            {
                if (linha.Trim() == "")
                    continue;

                string[] dados =
                    linha.Split(';');

                Aluno aluno =
                    new Aluno(
                        int.Parse(dados[0]),
                        dados[1],
                        int.Parse(dados[2]));

                alunos.Inserir(aluno);
            }
        }

        static void CarregarDisciplinas()
        {
            using StreamReader leitor =
                new StreamReader("Disciplinas.dat");

            string linha;

            while ((linha = leitor.ReadLine()) != null)
            {
                if (linha.Trim() == "")
                    continue;

                string[] dados =
                    linha.Split(';');

                Disciplina disciplina =
                    new Disciplina(
                        int.Parse(dados[0]),
                        dados[1],
                        double.Parse(dados[2]));

                disciplinas.Inserir(disciplina);
            }
        }

        static void CarregarMatriculas()
        {
            using StreamReader leitor =
                new StreamReader("Matriculas.dat");

            string linha;

            while ((linha = leitor.ReadLine()) != null)
            {
                if (linha.Trim() == "")
                    continue;

                string[] dados =
                    linha.Split(';');

                Matricula matricula =
                    new Matricula(
                        int.Parse(dados[0]),
                        int.Parse(dados[1]));

                matricula.Nota1 =
                    double.Parse(dados[2]);

                matricula.Nota2 =
                    double.Parse(dados[3]);

                matriculas.Inserir(matricula);
            }
        }
        static Aluno BuscarAluno(string valor)
        {
            No<Aluno> atual = alunos.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.Nome.Equals(valor,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return atual.Dado;
                }

                if (int.TryParse(valor, out int matricula))
                {
                    if (atual.Dado.Matricula == matricula)
                    {
                        return atual.Dado;
                    }
                }

                atual = atual.Proximo;
            }

            return null;
        }

        static Disciplina BuscarDisciplina(string valor)
        {
            No<Disciplina> atual =
                disciplinas.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.Nome.Equals(valor,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return atual.Dado;
                }

                if (int.TryParse(valor, out int codigo))
                {
                    if (atual.Dado.Codigo == codigo)
                    {
                        return atual.Dado;
                    }
                }

                atual = atual.Proximo;
            }

            return null;
        }

        static Matricula BuscarMatricula(
    int matriculaAluno,
    int codigoDisciplina)
        {
            No<Matricula> atual =
                matriculas.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.MatriculaAluno ==
                    matriculaAluno &&
                    atual.Dado.CodigoDisciplina ==
                    codigoDisciplina)
                {
                    return atual.Dado;
                }

                atual = atual.Proximo;
            }

            return null;
        }

        static int GerarMatricula()
        {
            int maior = 10000;

            No<Aluno> atual =
                alunos.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.Matricula > maior)
                {
                    maior =
                        atual.Dado.Matricula;
                }

                atual = atual.Proximo;
            }

            return maior + 1;
        }

        static int GerarCodigoDisciplina()
        {
            int maior = 100;

            No<Disciplina> atual =
                disciplinas.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.Codigo > maior)
                {
                    maior =
                        atual.Dado.Codigo;
                }

                atual = atual.Proximo;
            }

            return maior + 1;
        }

        static void Pausa()
        {
            Console.WriteLine("\nPressione qualquer tecla...");
            Console.ReadKey();
        }

        static void CadastrarAluno()
        {
            Console.Clear();

            Console.WriteLine("=== CADASTRO DE ALUNO ===");

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int idade = int.Parse(Console.ReadLine());

            int matricula = GerarMatricula();

            Aluno aluno =
                new Aluno(matricula, nome, idade);

            alunos.Inserir(aluno);

            Console.WriteLine($"\nAluno cadastrado.");
            Console.WriteLine($"Matrícula: {matricula}");

            Pausa();
        }

        static void CadastrarDisciplina()
        {
            Console.Clear();

            Console.WriteLine("=== CADASTRO DE DISCIPLINA ===");

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Nota mínima: ");
            double notaMinima =
                double.Parse(Console.ReadLine());

            int codigo =
                GerarCodigoDisciplina();

            Disciplina disciplina =
                new Disciplina(
                    codigo,
                    nome,
                    notaMinima);

            disciplinas.Inserir(disciplina);

            Console.WriteLine("\nDisciplina cadastrada.");
            Console.WriteLine($"Código: {codigo}");

            Pausa();
        }

        static void MatricularAluno()
        {
            Console.Clear();

            Console.WriteLine("=== MATRÍCULA ===");

            Aluno aluno = null;

            while (aluno == null)
            {
                Console.Write(
                    "Aluno (nome ou matrícula): ");

                string entrada =
                    Console.ReadLine();

                aluno = BuscarAluno(entrada);

                if (aluno == null)
                {
                    Console.WriteLine(
                        "Aluno não encontrado.");
                }
            }

            Disciplina disciplina = null;

            while (disciplina == null)
            {
                Console.Write(
                    "Disciplina (nome ou código): ");

                string entrada =
                    Console.ReadLine();

                disciplina =
                    BuscarDisciplina(entrada);

                if (disciplina == null)
                {
                    Console.WriteLine(
                        "Disciplina não encontrada.");
                }
            }

            Matricula existente =
                BuscarMatricula(
                    aluno.Matricula,
                    disciplina.Codigo);

            if (existente != null)
            {
                Console.WriteLine(
                    "\nAluno já matriculado.");

                Pausa();
                return;
            }

            Matricula matricula =
                new Matricula(
                    aluno.Matricula,
                    disciplina.Codigo);

            matriculas.Inserir(matricula);

            Console.WriteLine(
                "\nMatrícula realizada com sucesso.");

            Pausa();
        }

        static void AtribuirNota()
        {
            Console.Clear();

            Console.WriteLine("=== ATRIBUIR NOTAS ===");

            Aluno aluno = null;

            while (aluno == null)
            {
                Console.Write(
                    "Aluno (nome ou matrícula): ");

                aluno =
                    BuscarAluno(
                        Console.ReadLine());

                if (aluno == null)
                {
                    Console.WriteLine(
                        "Aluno não encontrado.");
                }
            }

            Disciplina disciplina = null;

            while (disciplina == null)
            {
                Console.Write(
                    "Disciplina (nome ou código): ");

                disciplina =
                    BuscarDisciplina(
                        Console.ReadLine());

                if (disciplina == null)
                {
                    Console.WriteLine(
                        "Disciplina não encontrada.");
                }
            }

            Matricula matricula =
                BuscarMatricula(
                    aluno.Matricula,
                    disciplina.Codigo);

            if (matricula == null)
            {
                Console.WriteLine(
                    "\nAluno não está matriculado nesta disciplina.");

                Pausa();
                return;
            }

            Console.Write("Nota 1: ");
            matricula.Nota1 =
                double.Parse(Console.ReadLine());

            Console.Write("Nota 2: ");
            matricula.Nota2 =
                double.Parse(Console.ReadLine());

            Console.WriteLine(
                "\nNotas registradas com sucesso.");

            Pausa();
        }

        static void ConsultarAlunos()
        {
            Console.Clear();

            Console.WriteLine(
                "=== CONSULTA DE ALUNOS ===\n");

            No<Aluno> atual =
                alunos.ObterInicio();

            while (atual != null)
            {
                Console.WriteLine(
                    $"Matrícula: {atual.Dado.Matricula}");

                Console.WriteLine(
                    $"Nome: {atual.Dado.Nome}");

                Console.WriteLine(
                    $"Idade: {atual.Dado.Idade}");

                Console.WriteLine();

                atual = atual.Proximo;
            }

            Pausa();
        }

        static void ConsultarDisciplinas()
        {
            Console.Clear();

            Console.WriteLine(
                "=== CONSULTA DE DISCIPLINAS ===\n");

            No<Disciplina> atual =
                disciplinas.ObterInicio();

            while (atual != null)
            {
                Console.WriteLine(
                    $"Código: {atual.Dado.Codigo}");

                Console.WriteLine(
                    $"Nome: {atual.Dado.Nome}");

                Console.WriteLine(
                    $"Nota mínima: {atual.Dado.NotaMinima}");

                Console.WriteLine();

                atual = atual.Proximo;
            }

            Pausa();
        }

        static void ConsultarAlunosDaDisciplina()
        {
            Console.Clear();

            Console.WriteLine(
                "=== ALUNOS DA DISCIPLINA ===");

            Disciplina disciplina = null;

            while (disciplina == null)
            {
                Console.Write(
                    "Disciplina (nome ou código): ");

                string entrada =
                    Console.ReadLine();

                disciplina =
                    BuscarDisciplina(entrada);

                if (disciplina == null)
                {
                    Console.WriteLine(
                        "Disciplina não encontrada.");
                }
            }

            Console.WriteLine();

            No<Matricula> atual =
                matriculas.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.CodigoDisciplina ==
                    disciplina.Codigo)
                {
                    Aluno aluno =
                        BuscarAluno(
                            atual.Dado.MatriculaAluno.ToString());

                    double media =
                        atual.Dado.CalcularMedia();

                    string situacao =
                        media >= disciplina.NotaMinima
                        ? "APROVADO"
                        : "REPROVADO";

                    Console.WriteLine(
                        $"Aluno: {aluno.Nome}");

                    Console.WriteLine(
                        $"Nota 1: {atual.Dado.Nota1}");

                    Console.WriteLine(
                        $"Nota 2: {atual.Dado.Nota2}");

                    Console.WriteLine(
                        $"Média: {media}");

                    Console.WriteLine(
                        $"Situação: {situacao}");

                    Console.WriteLine();
                }

                atual = atual.Proximo;
            }

            Pausa();
        }

        static void ConsultarDisciplinasDoAluno()
        {
            Console.Clear();

            Console.WriteLine(
                "=== DISCIPLINAS DO ALUNO ===");

            Aluno aluno = null;

            while (aluno == null)
            {
                Console.Write(
                    "Aluno (nome ou matrícula): ");

                string entrada =
                    Console.ReadLine();

                aluno =
                    BuscarAluno(entrada);

                if (aluno == null)
                {
                    Console.WriteLine(
                        "Aluno não encontrado.");
                }
            }

            Console.WriteLine();

            No<Matricula> atual =
                matriculas.ObterInicio();

            while (atual != null)
            {
                if (atual.Dado.MatriculaAluno ==
                    aluno.Matricula)
                {
                    Disciplina disciplina =
                        BuscarDisciplina(
                            atual.Dado.CodigoDisciplina.ToString());

                    double media =
                        atual.Dado.CalcularMedia();

                    string situacao =
                        media >= disciplina.NotaMinima
                        ? "APROVADO"
                        : "REPROVADO";

                    Console.WriteLine(
                        $"Disciplina: {disciplina.Nome}");

                    Console.WriteLine(
                        $"Nota 1: {atual.Dado.Nota1}");

                    Console.WriteLine(
                        $"Nota 2: {atual.Dado.Nota2}");

                    Console.WriteLine(
                        $"Média: {media}");

                    Console.WriteLine(
                        $"Situação: {situacao}");

                    Console.WriteLine();
                }

                atual = atual.Proximo;
            }

            Pausa();
        }

        static void SalvarArquivos()
        {
            SalvarAlunos();
            SalvarDisciplinas();
            SalvarMatriculas();
        }

        static void SalvarAlunos()
        {
            using StreamWriter escritor =
                new StreamWriter("Alunos.dat");

            No<Aluno> atual =
                alunos.ObterInicio();

            while (atual != null)
            {
                escritor.WriteLine(
                    $"{atual.Dado.Matricula};" +
                    $"{atual.Dado.Nome};" +
                    $"{atual.Dado.Idade}");

                atual = atual.Proximo;
            }
        }

        static void SalvarDisciplinas()
        {
            using StreamWriter escritor =
                new StreamWriter("Disciplinas.dat");

            No<Disciplina> atual =
                disciplinas.ObterInicio();

            while (atual != null)
            {
                escritor.WriteLine(
                    $"{atual.Dado.Codigo};" +
                    $"{atual.Dado.Nome};" +
                    $"{atual.Dado.NotaMinima}");

                atual = atual.Proximo;
            }
        }

        static void SalvarMatriculas()
        {
            using StreamWriter escritor =
                new StreamWriter("Matriculas.dat");

            No<Matricula> atual =
                matriculas.ObterInicio();

            while (atual != null)
            {
                escritor.WriteLine(
                    $"{atual.Dado.MatriculaAluno};" +
                    $"{atual.Dado.CodigoDisciplina};" +
                    $"{atual.Dado.Nota1};" +
                    $"{atual.Dado.Nota2}");

                atual = atual.Proximo;
            }
        }

    }
}
