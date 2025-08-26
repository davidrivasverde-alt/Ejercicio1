using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    class Program
    {
        static void Main(string[] args)
        {
            int largo, ancho, area;
            Console.WriteLine("Ingrese el largo del rectángulo: ");
            Console.WriteLine("Ingrese el ancho del rectángulo: ");
            largo = int.Parse(Console.ReadLine());
            ancho = int.Parse(Console.ReadLine());
            area = largo * ancho;
                Console.WriteLine("El área del rectángulo es:" + area);
        }
    }
}
