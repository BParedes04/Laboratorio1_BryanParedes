using System;
using System.Collections.Generic;
using System.Text;

namespace ControlCalificacionesBP
{
    internal class ControlCalificaciones
    {
        private double[] calificaciones = new double[10];

        // Método para guardar las calificaciones
        public void SetCalificaciones(double[] notas)
        {
            calificaciones = notas;
        }

        // Calcular el promedio general
        public double CalcularPromedio()
        {
            double suma = 0;
            foreach (double nota in calificaciones)
            {
                suma += nota;
            }
            return suma / calificaciones.Length;
        }

        // Obtener la nota más alta
        public double ObtenerNotaMasAlta()
        {
            double max = calificaciones[0];
            for (int i = 1; i < calificaciones.Length; i++)
            {
                if (calificaciones[i] > max)
                {
                    max = calificaciones[i];
                }
            }
            return max;
        }

        // Obtener la nota más baja
        public double ObtenerNotaMasBaja()
        {
            double min = calificaciones[0];
            for (int i = 1; i < calificaciones.Length; i++)
            {
                if (calificaciones[i] < min)
                {
                    min = calificaciones[i];
                }
            }
            return min;
        }

        // Contar estudiantes aprobados
        public int ContarAprobados()
        {
            int aprobados = 0;
            foreach (double nota in calificaciones)
            {
                if (nota >= 61)
                {
                    aprobados++;
                }
            }
            return aprobados;
        }

        // Contar estudiantes reprobados
        public int ContarReprobados()
        {
            int reprobados = 0;
            foreach (double nota in calificaciones)
            {
                if (nota < 61)
                {
                    reprobados++;
                }
            }
            return reprobados;
        }
    }
}
