using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add meg a neved: ");
            string neve=Console.ReadLine();
            Console.WriteLine("Adj meg egy szamot: ");
            int korod = int.Parse(Console.ReadLine());

            if (korod>=18)
            {
                Console.WriteLine($"{neve}Nagykorú");
            }
            else if (korod<18)
            {
                Console.WriteLine($"{neve}Kiskorú");
            }
            Console.ReadKey();
        }
    }
}
