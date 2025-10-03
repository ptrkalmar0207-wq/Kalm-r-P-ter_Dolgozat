using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladazt2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add meg az  elso szamot nekem");
            int elso = int.Parse(Console.ReadLine());
            Console.WriteLine("Második szamot add meg:");
            int ketto = int.Parse(Console.ReadLine());
            Console.WriteLine($"{elso%ketto}");

            Console.ReadKey();
        }
    }
}
