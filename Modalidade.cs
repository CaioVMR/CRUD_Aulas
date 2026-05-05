using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ConsoleApp2
{
    internal class Modalidade
    {
        List<Aula> _modalidadeAulas = new List<Aula>();


        public Aula Addaula(string nomeaula, int idaula, bool confirm, int horaaula)
        {
            Aula adicionar = new Aula(nomeaula, idaula, false, horaaula);
            _modalidadeAulas.Add(adicionar);
            return adicionar;
        }

        public List<Aula> ListarAula()
        {
            return _modalidadeAulas;
        }

        public void RemoverAula(string nomeaula)
        {
            var aularemover = ProcurarAula(nomeaula);
            if (aularemover != null)
            {
                _modalidadeAulas.Remove(aularemover);

            }


        }

        public void RemoverIdaula(int idaula)
        {
            var aulaidremover = ProcurarIdAula(idaula);
            if (aulaidremover != null)
            {
                _modalidadeAulas.Remove(aulaidremover);
            }

        }

        public Aula ProcurarAula(string nomeaula)
        {
            return _modalidadeAulas.FirstOrDefault(p => p.NomeAula.Equals(nomeaula, StringComparison.OrdinalIgnoreCase));

        }

        public Aula ProcurarIdAula(int idaula)
        {
            return _modalidadeAulas.FirstOrDefault(p => p.IdAula == idaula);
        }
    }
}
