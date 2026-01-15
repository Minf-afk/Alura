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
            string curso = "C#: criando sua primeira aplicação";
            Console.WriteLine(curso);

            string nome = "Mateus de ";
            string sobrenome = "Santana";
            Console.WriteLine(nome + sobrenome);
            
            string professor1 = "Daniel Portugal";
            string professor2 = "Guilherme Lima";
            Console.WriteLine(professor1);
            Console.WriteLine(professor2);
        }
    }
}
