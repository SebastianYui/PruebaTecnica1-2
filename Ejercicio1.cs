using System;

namespace PruebaTecnica1_2
{
    class Ejercicio1
    {

        //Funcion Recursiva(Se llama a si misma para realizar la Sucesion)

        static int Fibonacci(int n)
        {
            //(Posiciones originales para iniciar la susesion)
            if (n == 0) return 0;
            if (n == 1) return 1;
            //Calcula la susecion del "Lugar" del ciclo FOR
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }


       public static void Ejecutar()
        {
            Console.Write("Ingrese el numero limite para la susecion:  ");
            int numero = int.Parse(Console.ReadLine());

            Console.WriteLine($"\nSusecion de Fibonachi hasta el numero {numero}");
            for (int i = 0; i <= numero; i++)
            {
                //En este caso (I) es el valor de la posicion para realizar la susecion
                Console.Write(Fibonacci(i) + " ");
            }
            Console.WriteLine();
        }

    }

}

