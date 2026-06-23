using System;
using System.Collections.Generic;

interface IPagamento
{
    void RealizarPagamento(double valor);
}

class PagamentoCartao : IPagamento
{
    public void RealizarPagamento(double valor)
    {
        Console.WriteLine("Pagamento de R$" + valor + " realizado no CARTAO.");
    }
}

class PagamentoPix : IPagamento
{
    public void RealizarPagamento(double valor)
    {
        Console.WriteLine("Pagamento de R$" + valor + " realizado via PIX.");
    }
}

class Aula
{
    public string Titulo { get; set; }

    public Aula(string titulo)
    {
        Titulo = titulo;
    }
}

abstract class Curso
{
    public string Nome { get; set; }
    public List<Aula> Aulas { get; set; } = new List<Aula>();

    public void AdicionarAula(Aula aula)
    {
        Aulas.Add(aula);
    }

    public abstract void ProcessarMatricula();
}

class CursoGratuito : Curso
{
    public override void ProcessarMatricula()
    {
        Console.WriteLine("Curso gratuito. Matricula realizada!");
    }
}

class CursoPago : Curso
{
    public double Preco { get; set; }

    public override void ProcessarMatricula()
    {
        Console.WriteLine("Curso pago: R$" + Preco);

        Console.WriteLine("Escolha forma de pagamento:");
        Console.WriteLine("1 - Cartao");
        Console.WriteLine("2 - Pix");

        int op = int.Parse(Console.ReadLine());

        IPagamento pagamento;

        if (op == 1)
            pagamento = new PagamentoCartao();
        else
            pagamento = new PagamentoPix();

        pagamento.RealizarPagamento(Preco);
    }
}

class Progresso
{
    public double Percentual { get; set; }

    public void AtualizarProgresso(double valor)
    {
        Percentual += valor;

        if (Percentual > 100)
            throw new Exception("Progresso acima de 100%!");

        Console.WriteLine("Progresso atual: " + Percentual + "%");
    }
}

class Matricula
{
    public Curso Curso { get; set; }
    public Progresso Progresso { get; set; } = new Progresso();

    public void RegistrarMatricula(string nomeAluno)
    {
        Console.WriteLine("Aluno " + nomeAluno + " matriculado no curso " + Curso.Nome);
    }
}

class Aluno
{
    public string Nome { get; set; }
    public List<Matricula> Matriculas { get; set; } = new List<Matricula>();

    public void Matricular(Curso curso)
    {
        if (Matriculas.Exists(mat => mat.Curso == curso))
            throw new Exception("Matricula duplicada!");

        Matricula matricula = new Matricula();
        matricula.Curso = curso;

        curso.ProcessarMatricula();

        matricula.RegistrarMatricula(Nome);

        Matriculas.Add(matricula);
    }

    public void VisualizarProgresso()
    {
        Console.WriteLine("\n=== PROGRESSO ===");

        foreach (var matricula in Matriculas)
        {
            Console.WriteLine("Curso: " + matricula.Curso.Nome + " - " + matricula.Progresso.Percentual + "%");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Digite seu nome: ");

            Aluno aluno = new Aluno();
            aluno.Nome = Console.ReadLine();

            CursoGratuito curso1 = new CursoGratuito
            {
                Nome = "Logica de Programacao"
            };

            curso1.AdicionarAula(new Aula("Variaveis"));
            curso1.AdicionarAula(new Aula("Estruturas de Decisao"));
            curso1.AdicionarAula(new Aula("Loops"));

            CursoPago curso2 = new CursoPago
            {
                Nome = "C Sharp Avancado",
                Preco = 200
            };

            curso2.AdicionarAula(new Aula("Classes e Objetos"));
            curso2.AdicionarAula(new Aula("Heranca"));
            curso2.AdicionarAula(new Aula("Polimorfismo"));

            CursoPago curso3 = new CursoPago
            {
                Nome = "Banco de Dados",
                Preco = 150
            };

            curso3.AdicionarAula(new Aula("Modelagem de Dados"));
            curso3.AdicionarAula(new Aula("SQL Basico"));
            curso3.AdicionarAula(new Aula("Consultas Avancadas"));

            List<Curso> cursos = new List<Curso>()
            {
                curso1,
                curso2,
                curso3
            };

            int opcao;

            do
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1 - Listar cursos");
                Console.WriteLine("2 - Matricular");
                Console.WriteLine("3 - Ver progresso");
                Console.WriteLine("4 - Estudar");
                Console.WriteLine("5 - Ver aulas dos cursos");
                Console.WriteLine("0 - Sair");

                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("\nCursos disponiveis:");

                        for (int i = 0; i < cursos.Count; i++)
                        {
                            Console.WriteLine((i + 1) + " - " + cursos[i].Nome);
                        }
                        break;

                    case 2:
                        Console.WriteLine("\nEscolha o curso:");

                        for (int i = 0; i < cursos.Count; i++)
                        {
                            Console.WriteLine((i + 1) + " - " + cursos[i].Nome);
                        }

                        int escolha = int.Parse(Console.ReadLine()) - 1;

                        if (escolha >= 0 && escolha < cursos.Count)
                            aluno.Matricular(cursos[escolha]);
                        else
                            Console.WriteLine("Curso invalido!");

                        break;

                    case 3:
                        aluno.VisualizarProgresso();
                        break;

                    case 4:
                        if (aluno.Matriculas.Count == 0)
                        {
                            Console.WriteLine("Voce nao esta matriculado em nenhum curso.");
                            break;
                        }

                        Console.WriteLine("\nEscolha o curso para estudar:");

                        for (int i = 0; i < aluno.Matriculas.Count; i++)
                        {
                            Console.WriteLine((i + 1) + " - " + aluno.Matriculas[i].Curso.Nome);
                        }

                        int idx = int.Parse(Console.ReadLine()) - 1;

                        if (idx >= 0 && idx < aluno.Matriculas.Count)
                        {
                            aluno.Matriculas[idx].Progresso.AtualizarProgresso(20);
                        }
                        else
                        {
                            Console.WriteLine("Opcao invalida!");
                        }
                        break;

                    case 5:
                        Console.WriteLine("\n=== CURSOS E AULAS ===");

                        foreach (var curso in cursos)
                        {
                            Console.WriteLine("\nCurso: " + curso.Nome);

                            foreach (var aula in curso.Aulas)
                            {
                                Console.WriteLine("- " + aula.Titulo);
                            }
                        }
                        break;
                }

            } while (opcao != 0);

            Console.WriteLine("Sistema encerrado.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
        }

        Console.ReadKey();
    }
}