using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    public class Aula
    {

        public string NomeAula { get; private set; }
        public int IdAula { get; private set; }

        public bool Confirmacao { get; private set; }
        public int Horaaula { get; private set; }


        public Aula(string nomeaula, int idaula, bool confirm, int horaaula)
        {  


            NomeAula = nomeaula;
            IdAula = idaula;
            Confirmacao = confirm;
            Horaaula = horaaula;

        }
        public override string ToString()
        {
            return Confirmacao ? $"[Matriculado] - {NomeAula} - Id:{IdAula} - Horárioa: {Horaaula}h" :
                $"[Não Matriculado] - Aula: {NomeAula} - Id:{IdAula}- Horário: {Horaaula}h";
        }

    }
}

