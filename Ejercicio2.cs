using System;
using System.Collections.Generic;
using System.Text;

/*
 Requisitos del Ejercicio:
Ejercicio 2: Manipulación de archivos de texto.
•	Crear una aplicación que solicite el nombre de un archivo y un texto.
•	Se debe de crear un archivo de texto plano con el nombre ingresado.
•	En el archivo creado se deberá guardar cada palabra del texto ingresado en una línea separada. = (Este Documento es clacificado)
•	Mostrar una notificación en caso de que la operación se realice con éxito, mostrando la ruta donde se guardo el archivo de texto plano creado anteriormente.
 */

namespace PruebaTecnica1_2
{
    class Ejercicio2
    {
        public static void Ejecutar()
        {

            Console.WriteLine("Escriba aqui el nombre que tendra su Archivo:  ");
            string nombreArchivo = Console.ReadLine();

            Console.WriteLine("Ahora Escriba el texto que tendra su archivo");
            string texto = Console.ReadLine();

            //Creacion de la ruta del Archivo

            // Uso de Signo $ para insertar codigo dentro de un texto
            string rutaArchivo = $"{nombreArchivo}.txt";

            //Estructura de control de errores para capturar el error al realizar la operacion
            try
            {
                //Guarda las palabras en un array y las separa con la palabra reservada (SPLIT)
                string[] palabras = texto.Split(' ');

                //Creacion del archivo
                File.WriteAllLines(nombreArchivo, palabras);

                Console.WriteLine($"\nEl archivo que tu creaste esta dentro de:  {Path.GetFullPath(rutaArchivo)}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nombre del error generado: {ex.Message}");


            }
        }
    }
}
