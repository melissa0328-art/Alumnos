using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alumnos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dame tu nombre");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingresa tu calificacion");
            double calificacion1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingresa mi segunda calificacion");
            double calificacion2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("ingresa mi tercera calificacion");
            double calificacion3 = Convert.ToDouble(Console.ReadLine());

            Alumno alumno = new Alumno
            {
                Nmbre = nombre,
                Calificaciones = new List<double> { calificacion1, calificacion2, calificacion3 }
            };
            double promedio = (calificacion1 + calificacion2 + calificacion3) / 3;

            // Mostrar resultado
            Console.WriteLine($"\nEl alumno {nombre} tiene un promedio de: {promedio:F2}");

            // Esperar antes de cerrar
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
        }
    }
}
