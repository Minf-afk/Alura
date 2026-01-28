using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Media;
using System.Threading;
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

            void ExibirMenu() 
            { 
            Console.WriteLine("\nDigite 1 para que o Dustin cante para a Suzy: ");
            Console.WriteLine("Digite 2 para o Will voltar do mundo invertido: ");
            Console.WriteLine("Digite 3 para que o Hopper deixe o Mike ficar mais tempo com a On: ");
            Console.WriteLine("Digite 4 para a On derrotar um Demogorgon: ");
            Console.WriteLine("Digite 5 para salvar a Max do Vecna: ");
            Console.WriteLine("Digite 6 para sair do mundo invertido: ");

            }

            void TocarMusica(string caminho)
            {
                SoundPlayer player = new SoundPlayer();
                player.Play();
            }

            Console.WriteLine("\nDigite a sua opção : \n");

            string digitoOpcao = Console.ReadLine();
            int opcaoEscolhida = int.Parse(digitoOpcao);

            switch (opcaoEscolhida)
            {
                case 1: DustinSuzy();
                    break;
                case 2: WillRetorno();
                    break;
                case 3: HopperOpressor();
                    break;
                case 4: OnPower();
                    break;
                case 5: SalvandoMax();
                    break;
                case 6: SairMundo();
                    break;
            }

            void DustinSuzy()
            {
                Console.Clear();
                Console.WriteLine("Se prepare para um grande show!!\n");
                
                Thread.Sleep(5000);

            }

            void WillRetorno()
            {
                Console.Clear();
                Console.WriteLine("Will sente o arrepio, cai no chão --- mas volta do mundo invertido!");
                Thread.Sleep(4000);
                Console.ReadKey();
                ExibirMenu();
            }

            void HopperOpressor()
            {
                Console.WriteLine();
            }

            void OnPower()
            {
                Console.WriteLine();
            }

            void SalvandoMax()
            {
                Console.Clear();
                Console.WriteLine("Lucas aperta o toca fita...");
                TocarMusica("Kate_Bush_-_Running_Up_That_Hill_Stranger_Things_Naxsy_Remix__mp3.pm_");
                Thread.Sleep(15000);
                Console.WriteLine("Max se salva do Vecna");
                Console.ReadKey();
                Console.Clear();
                ExibirMenu();

            }

            void SairMundo()
            {
                Console.WriteLine();
            }

        }
    }
}
