using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imovel.Entidades
{
    internal class Velho : Imovel
    {
        public double Adicional { get; private set; }
        public Velho(string endereco, double preco)
            : base(endereco, preco)
        {
            Adicional = 0;
        }
        public void novoPreco(double novoPreco)
        {
            Adicional = Preco - (Preco / 5);
        }
        public void exibeDados()
        {
            novoPreco(Preco);
            Console.WriteLine("O endereço da casa velha é: " + Endereco + "\nO valor da casa velha é: " + Adicional);
        }


        public static void dadosNovo()
        {
            Console.WriteLine("Digite o endereço da casa velha:");
            string endereco = Console.ReadLine();
            Console.WriteLine("Digite o preço da casa velha:");
            double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Velho x = new Velho(endereco, preco);
            x.exibeDados();
        }
    }
}
