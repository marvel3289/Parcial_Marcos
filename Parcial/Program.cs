/*
Try-Catch atrapa el error y permite manejarlo de forma controlada
para evitar tantos inconvenientes ya que esto permitira que al usuario no se le cierre el programa
de forma inesperada, he incluso le podria simplemente arrojar una alerta
y le permitirira continuar trabajando.
*/


using System;               // Importamos el espacio de nombres básico de C#
using System.Collections.Generic; // Para poder usar listas genéricas
using System.Linq;          // Para poder usar las consultas LINQ

namespace RegistroNotas       // Definimos un espacio de nombres propio
{
    class Program             // Clase principal del programa
    {
        static void Main(string[] args)   // Método principal que se ejecuta al iniciar el programa
        {
            // Creamos una lista genérica de tipo double para almacenar las notas de los cursos
            List<double> notas = new List<double>();

            // Agregamos al menos 10 notas (pueden representar 10 cursos distintos)
            notas.Add(85.5);  // Nota 1
            notas.Add(70.0);  // Nota 2
            notas.Add(90.3);  // Nota 3
            notas.Add(68.5);  // Nota 4
            notas.Add(100.0); // Nota 5
            notas.Add(77.2);  // Nota 6
            notas.Add(88.8);  // Nota 7
            notas.Add(92.1);  // Nota 8
            notas.Add(60.0);  // Nota 9
            notas.Add(74.5);  // Nota 10

            try // Usamos try-catch para capturar la excepción si la lista está vacía
            {
                // Verificamos si la lista está vacía
                if (!notas.Any()) // .Any() de LINQ devuelve true si la lista tiene elementos
                {
                    // Si la lista está vacía lanzamos una excepción
                    throw new InvalidOperationException("No se puede calcular el promedio de una lista vacía.");
                }

                // Calculamos el promedio con LINQ utilizando el método Average()
                double promedio = notas.Average();

                // Mostramos el promedio en pantalla
                Console.WriteLine("El promedio de las notas es: " + promedio);
            }
            catch (InvalidOperationException ex) // Capturamos específicamente la excepción de lista vacía
            {
                // Mostramos el mensaje de error
                Console.WriteLine("Error: " + ex.Message);
            }

            // Pausamos la consola para que el usuario pueda ver el resultado
            Console.ReadLine();
        }
    }
}
