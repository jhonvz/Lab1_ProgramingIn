using System;

namespace Lab1_1137521
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Hola mundo");
            Console.WriteLine("soy " + nombre);
            /*la instruccion writeline al terminar de escribir el texto baja unalinea mientras que write empieza donde se quedo el texto anterior  */
            Console.Write("Hola mundo");
            Console.Write("soy " + nombre);
            Console.ReadKey();
        }
    }
}