using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AREA_DE_UN_TRIANGULO
{
    class Program
    {
        static void Main(string[] args)
        {
            float b, a, res;
            Console.WriteLine("Ingrese la Base:");
            b = float.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese Altura:");
            a = float.Parse(Console.ReadLine());
            res = (b * a) / 2;
            Console.WriteLine("El área del Triángulo es: " + res);

        }
    }
}
