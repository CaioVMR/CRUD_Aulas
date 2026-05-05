using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    public class Pessoa
    {
        public string Nome { get; private set; }
        public string CPF { get; private set; }

        public string Telefone { get; private set; }

        public string Endereco { get; private set; }



        public Pessoa(string nome, string cpf, string telefone, string endereco)
        {

            Nome = nome;
            CPF = cpf;
            Telefone = telefone;
            Endereco = endereco;
            // Adicionar Condição para o telefone e para o CPF
        }



        public override string ToString()
        {
            return "Nome: " + Nome
            + ", CPF: " + CPF
            + ", Telefone: " + Telefone
            + ", Endereço: " + Endereco;


        }

    }
}
