using System;

namespace NotasCuartoAnio
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables para guardar los récords (asumiendo notas del 1 al 10)
            double notaMaxima = -1;
            string alumnoNotaMax = "";

            double notaMinima = 11;
            string alumnoNotaMin = "";

            // Variables para el promedio general de la clase
            double sumaPromediosClase = 0;
            int cantidadAlumnos = 0;

            string continuar = "s";

            Console.WriteLine("=== SISTEMA DE NOTAS DE 4TO AÑO ===");

            // Ciclo para ingresar alumnos hasta que el usuario decida parar
            while (continuar.ToLower() == "s")
            {
                Console.Write("\nIngrese el nombre del alumno: ");
                string nombre = Console.ReadLine();

                // Ingreso de las 5 notas
                Console.Write("Ingrese nota de TP 1: ");
                double tp1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese nota de TP 2: ");
                double tp2 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese nota de Examen: ");
                double examen = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese nota de TP 3: ");
                double tp3 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese nota de Presentación Grupal: ");
                double presentacion = Convert.ToDouble(Console.ReadLine());

                // Calculamos el promedio individual del alumno
                double promedioAlumno = (tp1 + tp2 + examen + tp3 + presentacion) / 5.0;
                Console.WriteLine($"-> Promedio de {nombre}: {promedioAlumno:F2}");

                // Verificamos si es la nota máxima hasta el momento
                if (promedioAlumno > notaMaxima)
                {
                    notaMaxima = promedioAlumno;
                    alumnoNotaMax = nombre;
                }

                // Verificamos si es la nota mínima hasta el momento
                if (promedioAlumno < notaMinima)
                {
                    notaMinima = promedioAlumno;
                    alumnoNotaMin = nombre;
                }

                // Acumulamos para el promedio general de la clase
                sumaPromediosClase += promedioAlumno;
                cantidadAlumnos++;

                Console.Write("\n¿Desea ingresar otro alumno? (s/n): ");
                continuar = Console.ReadLine();
            }

            // Calculamos el promedio final de toda la clase
            double promedioClase = sumaPromediosClase / cantidadAlumnos;

            // Mostramos los resultados finales
            Console.WriteLine("\n========================================");
            Console.WriteLine("RESULTADOS FINALES DE 4TO AÑO");
            Console.WriteLine($"Nota máxima: {notaMaxima:F2} (Alumno: {alumnoNotaMax})");
            Console.WriteLine($"Nota mínima: {notaMinima:F2} (Alumno: {alumnoNotaMin})");
            Console.WriteLine($"Promedio general de la clase: {promedioClase:F2}");
            Console.WriteLine("========================================");

            Console.ReadKey(); // Pausa para que no se cierre la consola
        }
    }
}

