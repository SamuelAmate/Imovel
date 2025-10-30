using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imovel.Entidades
{
    internal class Imovel
    {
        public string Endereco { get; private set; }
        public double Preco { get; private set; }


        public Imovel() { }

        public Imovel(string endereco, double preco)
        {
            Endereco = endereco;
            Preco = preco;
        }

        public void exibeDados()
        {
            Console.WriteLine("O endereço da casa é: " + Endereco + "\nO valor da casa é: " + Preco);
        }


        public static void dadosImovel()
        {
            Console.WriteLine("Digite o endereço da casa:");
            string endereco = Console.ReadLine();

            Console.WriteLine("Digite o preço da casa:");
            double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Imovel x = new Imovel(endereco, preco);

            x.exibeDados();
        }
    }
}
