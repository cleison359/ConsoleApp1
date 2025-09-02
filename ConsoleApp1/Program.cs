using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje 
            Console.WriteLine("Bienvenido a CH");

            //--definir variables --
            int a, b, producto;

            //-- entrada de datos --
            Console.WriteLine("ingrese primer numero")
            //guardar valor de la consola 
            a = int.Parse(Console.ReadLine());
            a = Convert.ToInt32(Console.ReadLine());
            a = int.TryParse(Console.ReadLine());
            //a = int.tryparse(console.readline()); //boolean true o false 

            Console.WriteLine("ingrese segundo numero")
            //guardar valor de la consola 
            b = Convert.ToInt32(Console.ReadLine());
            //a = int.tryparse(console.readline()); //boolean true o false 

            //-- proceso --
            producto = a * b;

            //-- salida de datos --
            Console.WriteLine("el producto es: " + (producto + 2);
            Console.WriteLine($"el producto de: {a} * {b} = {producto}");


            //Detener pantalla para mostrar un resultado
            Console.
        }
    }
}
