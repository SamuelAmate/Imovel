using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imovel.Entidades
{
    internal class Novo : Imovel
    {
        public double Adicional { get; private set; }
        public Novo(string endereco, double preco)
            : base(endereco, preco)
        {
            Adicional = 0;
        }
        public void novoPreco(double novoPreco)
        {
            Adicional = (Preco / 5) + Preco;
        }
        public void exibeDados()
        {
            novoPreco(Preco);
            Console.WriteLine("O endereço da casa é: " + Endereco + "\nO valor da casa é: " + Adicional);
        }


        public static void dadosNovo()
        {
            Console.WriteLine("Digite o endereço da casa nova:");
            string endereco = Console.ReadLine();
            Console.WriteLine("Digite o preço da casa nova:");
            double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Novo x = new Novo(endereco, preco);
            x.exibeDados();
        }
    }
}
