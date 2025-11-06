using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alumnos
{
    internal class Alumno
    {
        public string Nmbre { get; set; }
        public List<double> Calificaciones { get; set; }
        public double CalcularPromedio(List<Double> Calificaciones)
        {
            double sumaCalificacion = 0;
            if (Calificaciones == null || Calificaciones.Count == 0)
            {
                throw new InvalidOperationException("No hay calificaciones para calcular el promedio.");
            }
            foreach (var calificacion in Calificaciones)
            {
                sumaCalificacion =+ calificacion;
            }
            double suma = Calificaciones.Sum();
            return sumaCalificacion / Calificaciones.Count;
        }

        internal double CalcularPromedio(object calificacion)
        {
            throw new NotImplementedException();
        }

        internal double CalcularPromedio()
        {
            throw new NotImplementedException();
        }
    }

}
