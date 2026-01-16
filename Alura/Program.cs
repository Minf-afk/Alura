using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alura
{
    public class Program
    {
        static void Main(string[] args)
        {
            string mensagemDeBoasVindas = "Seja Bem-Vindo ao Upside Down";
            string nomeDoPrograma = (@"
██╗░░░██╗██████╗░░██████╗██╗██████╗░███████╗  ██████╗░░█████╗░░██╗░░░░░░░██╗███╗░░██╗
██║░░░██║██╔══██╗██╔════╝██║██╔══██╗██╔════╝  ██╔══██╗██╔══██╗░██║░░██╗░░██║████╗░██║
██║░░░██║██████╔╝╚█████╗░██║██║░░██║█████╗░░  ██║░░██║██║░░██║░╚██╗████╗██╔╝██╔██╗██║
██║░░░██║██╔═══╝░░╚═══██╗██║██║░░██║██╔══╝░░  ██║░░██║██║░░██║░░████╔═████║░██║╚████║
╚██████╔╝██║░░░░░██████╔╝██║██████╔╝███████╗  ██████╔╝╚█████╔╝░░╚██╔╝░╚██╔╝░██║░╚███║
░╚═════╝░╚═╝░░░░░╚═════╝░╚═╝╚═════╝░╚══════╝  ╚═════╝░░╚════╝░░░░╚═╝░░░╚═╝░░╚═╝░░╚══╝
");

            Console.WriteLine(nomeDoPrograma);
            Console.WriteLine(mensagemDeBoasVindas);

            Console.WriteLine("\nDigite 1 para que o Dustin cante para a Suzy: ");
            Console.WriteLine("Digite 2 para o Will voltar do mundo invertido: ");
            Console.WriteLine("Digite 3 para que o Hopper deixe o Mike ficar mais tempo com a On: ");
            Console.WriteLine("Digite 4 para a On derrotar um Demogorgon: ");
            Console.WriteLine("Digite 5 para salvar a Max do Vecna: ");
            Console.WriteLine("Digite 6 para sair do mundo invertido: ");

            Console.WriteLine("\nDigite a sua opção : \n");

            string digitoOpcao = Console.ReadLine();
            int opcaoEscolhida = int.Parse(digitoOpcao);

            switch (opcaoEscolhida)
            {
                case 1: Console.WriteLine("\nVocê escolheu a opção 1");
                    break;
                case 2: Console.WriteLine("Você escolheu a opção 2");
                    break;
                case 3: Console.WriteLine("Você escolheu a opção 3");
                    break;
                case 4: Console.WriteLine("Você escolheu a opção 4");
                    break;
                case 5: Console.WriteLine("Você escolheu a opção 5");
                    break;
                case 6: Console.WriteLine("Você escolheu a opção 6");
                    break;
            }
        }
    }
}
