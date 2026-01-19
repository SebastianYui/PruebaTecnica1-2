using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace PruebaTecnica1_2
{
     class Principal
    {
        static void Main()
        {
            Console.WriteLine("Elije cual ejercicio deseas utilizar");
            Console.WriteLine("1. Serie de Fibonacci  2. Creacion de archivo de texto");

            string opcion = Console.ReadLine();

            if (opcion == "1")
                Ejercicio1.Ejecutar();

            else if (opcion == "2")
                Ejercicio2.Ejecutar();

            else Console.WriteLine("opcion no Valida");


    }
}
