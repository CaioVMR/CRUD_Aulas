using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2
{
    public class Aluno : Pessoa
    {
        public int IdAluno { get; private set; }

        private List<Aula> _aulasMatriculadas = new List<Aula>();

        public Aluno(
            int idAluno,
            string nome,
            string cpf,
            string telefone,
            string endereco
        ) : base(nome, cpf, telefone, endereco)
        {
            if (idAluno <= 0)
                throw new ArgumentException("ID do aluno deve ser positivo.");

            IdAluno = idAluno;
        }

        // Matricular aluno em aula
        public bool MatricularAula(Aula aula)
        {
            if (aula == null)
            {
                Console.WriteLine("Aula inválida.");
                return false;
            }

            bool jaMatriculado = _aulasMatriculadas
                .Any(a => a.IdAula == aula.IdAula);

            if (jaMatriculado)
            {
                Console.WriteLine("Aluno já está matriculado nessa aula.");
                return false;
            }

            aula.DefinirConfirmacao(true);
            _aulasMatriculadas.Add(aula);

            Console.WriteLine("Matrícula realizada com sucesso.");
            return true;
        }

        // Cancelar matrícula
        public bool CancelarMatricula(int idAula)
        {
            var aula = _aulasMatriculadas
                .FirstOrDefault(a => a.IdAula == idAula);

            if (aula == null)
            {
                Console.WriteLine("Aula não encontrada.");
                return false;
            }

            aula.DefinirConfirmacao(false);
            _aulasMatriculadas.Remove(aula);

            Console.WriteLine("Matrícula cancelada.");
            return true;
        }

        public List<Aula> ListarAulasMatriculadas()
        {
            return _aulasMatriculadas;
        }

        public override string ToString()
        {
            return $"[Aluno #{IdAluno}] {base.ToString()}";
        }
    }
}