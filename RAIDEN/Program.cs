using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAIDEN
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //solicitar e imprimir el nombre , la edad
            //y la estatura de un alumno
            //ademas mostrar en que año nacio

            //ENTRADA (declarar variables)

            string nombre; //nombre  : juan perez
            int edad; //edad    : 20
            float estatura; //estatura: 1.78
            int aniodenacimiento;//año 
            //float.12332.123456789
            //double:123.123456789123456789
            //decimal:10.123456789123456789123456789123456789


            //PROCESO (logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();//Leer ingresando x teclado
            Console.Beep(800, 500);    
            Console.WriteLine("ingrese su edad");
            edad =int.Parse(Console.ReadLine());
            Console.Beep(100, 700);
            Console.WriteLine("Ingrese su estatura");
            estatura =float.Parse(Console.ReadLine());
            Console.Beep(100, 500);
            aniodenacimiento = 2025 - edad;

            //SALIDA (mostrar los resultados)
            Console.WriteLine(" Bienvenido");
            Console.WriteLine(nombre +" Tu edad es : " + edad);
            Console.WriteLine(" Tu nacistes el año : " + aniodenacimiento);
           
        }
    }
}
