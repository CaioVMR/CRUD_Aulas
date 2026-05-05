using System;
using System.Collections.Generic;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Modalidade modalidade = new Modalidade();
            List<Aluno> alunos = new List<Aluno>();

            bool sistemaAtivo = true;

            while (sistemaAtivo)
            {
                Console.WriteLine("\n===== SISTEMA DE MATRÍCULA =====");
                Console.WriteLine("1 - Criar Aula");
                Console.WriteLine("2 - Listar Aulas");
                Console.WriteLine("3 - Cadastrar Aluno");
                Console.WriteLine("4 - Matricular Aluno em Aula");
                Console.WriteLine("5 - Cancelar Matrícula");
                Console.WriteLine("6 - Listar Alunos");
                Console.WriteLine("7 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CriarAula(modalidade);
                        break;

                    case "2":
                        ListarAulas(modalidade);
                        break;

                    case "3":
                        CadastrarAluno(alunos);
                        break;

                    case "4":
                        MatricularAluno(alunos, modalidade);
                        break;

                    case "5":
                        CancelarMatricula(alunos);
                        break;

                    case "6":
                        ListarAlunos(alunos);
                        break;

                    case "7":
                        sistemaAtivo = false;
                        Console.WriteLine("Encerrando sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }

        static void CriarAula(Modalidade modalidade)
        {
            Console.Write("Nome da aula: ");
            string nome = Console.ReadLine();

            Console.Write("ID da aula: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Horário da aula: ");
            int horario = int.Parse(Console.ReadLine());

            modalidade.Addaula(nome, id, false, horario);

            Console.WriteLine("Aula criada com sucesso!");
        }

        static void ListarAulas(Modalidade modalidade)
        {
            var aulas = modalidade.ListarAula();

            if (aulas.Count == 0)
            {
                Console.WriteLine("Nenhuma aula cadastrada.");
                return;
            }

            Console.WriteLine("\nLista de aulas:");
            foreach (var aula in aulas)
            {
                Console.WriteLine(aula);
            }
        }

        static void CadastrarAluno(List<Aluno> alunos)
        {
            Console.Write("ID do aluno: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("CPF: ");
            string cpf = Console.ReadLine();

            Console.Write("Telefone: ");
            string telefone = Console.ReadLine();

            Console.Write("Endereço: ");
            string endereco = Console.ReadLine();

            Aluno aluno = new Aluno(id, nome, cpf, telefone, endereco);
            alunos.Add(aluno);

            Console.WriteLine("Aluno cadastrado com sucesso!");
        }

        static void MatricularAluno(List<Aluno> alunos, Modalidade modalidade)
        {
            Console.Write("Digite o ID do aluno: ");
            int idAluno = int.Parse(Console.ReadLine());

            var aluno = alunos.Find(a => a.IdAluno == idAluno);

            if (aluno == null)
            {
                Console.WriteLine("Aluno não encontrado.");
                return;
            }

            Console.Write("Digite o nome da aula: ");
            string nomeAula = Console.ReadLine();

            var aula = modalidade.ProcurarAula(nomeAula);

            if (aula == null)
            {
                Console.WriteLine("Aula não encontrada.");
                return;
            }

            aluno.MatricularAula(aula);
            Console.WriteLine("Aluno matriculado com sucesso!");
        }

        static void CancelarMatricula(List<Aluno> alunos)
        {
            Console.Write("Digite o ID do aluno: ");
            int idAluno = int.Parse(Console.ReadLine());

            var aluno = alunos.Find(a => a.IdAluno == idAluno);

            if (aluno == null)
            {
                Console.WriteLine("Aluno não encontrado.");
                return;
            }

            Console.Write("Digite o ID da aula: ");
            int idAula = int.Parse(Console.ReadLine());

            bool sucesso = aluno.CancelarMatricula(idAula);

            if (sucesso)
            {
                Console.WriteLine("Matrícula cancelada com sucesso.");
            }
        }

        static void ListarAlunos(List<Aluno> alunos)
        {
            if (alunos.Count == 0)
            {
                Console.WriteLine("Nenhum aluno cadastrado.");
                return;
            }

            Console.WriteLine("\nLista de alunos:");

            foreach (var aluno in alunos)
            {
                Console.WriteLine(aluno);

                var aulas = aluno.ListarAulasMatriculadas();

                if (aulas.Count > 0)
                {
                    Console.WriteLine("Aulas matriculadas:");

                    foreach (var aula in aulas)
                    {
                        Console.WriteLine($" - {aula}");
                    }
                }

                Console.WriteLine("----------------------");
            }
        }
    }
}