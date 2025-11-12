using System;
using System.Collections.Generic;

namespace RegistroNotasFinal
{
    // lase Alumno
    public class Alumno
    {
        // Propiedades del alumno
        public string Nombre { get; set; }
        public float Nota1 { get; set; }
        public float Nota2 { get; set; }
        public float Nota3 { get; set; }
        public float Nota4 { get; set; }

        // Constructor  inicializar el alumno
        public Alumno(string nombre, float n1, float n2, float n3, float n4)
        {
            Nombre = nombre;
            Nota1 = n1;
            Nota2 = n2;
            Nota3 = n3;
            Nota4 = n4;

        }

        //  promedio del alumno
        public float CalcularPromedio()
        {
            return (Nota1 + Nota2 + Nota3 + Nota4) / 4;
        }

        //  devuelve si el alumno está aprobado o desaprobado
        public string Estado()
        {
            return CalcularPromedio() >= 6 ? "Aprobado" : "Desaprobado";
        }
    }

    //  gestionar la lista de alumnos
    public class RegistroNotas
    {
        private List<Alumno> alumnos = new List<Alumno>();

        // agregar un alumno al registro
        public void AgregarAlumno()
        {
            Console.Write("Ingrese nombre del alumno: ");
            string nombre = Console.ReadLine();

            float n1 = LeerNota("Ingrese Nota 1: ");
            float n2 = LeerNota("Ingrese Nota 2: ");
            float n3 = LeerNota("Ingrese Nota 3: ");
            float n4 = LeerNota("Ingrese Nota 4: ");

            Alumno nuevo = new Alumno(nombre, n1, n2, n3, n4);
            alumnos.Add(nuevo);

            Console.WriteLine(" Alumno cargado exitosamente.\n");
        }

        //  validar las notas
        private float LeerNota(string mensaje)
        {
            float nota;
            do
            {
                Console.Write(mensaje);
                if (!float.TryParse(Console.ReadLine(), out nota) || nota < 1 || nota > 10)
                {
                    Console.WriteLine(" Error: la nota debe estar entre 1 y 10. Intente nuevamente.");
                }
            } while (nota < 1 || nota > 10);

            return nota;
        }

        //  todos los alumnos registrados
        public void MostrarRegistros()
        {
            Console.WriteLine("\n--- REGISTRO DE NOTAS ---");

            if (alumnos.Count == 0)
            {
                Console.WriteLine("No hay alumnos registrados.\n");
                return;
            }

            foreach (Alumno a in alumnos)
            {
                float promedio = a.CalcularPromedio();
                Console.WriteLine($"Alumno: {a.Nombre}");
                Console.WriteLine($"Notas: {a.Nota1}, {a.Nota2}, {a.Nota3}, {a.Nota4}");
                Console.WriteLine($"Promedio: {promedio:F2} - Estado: {a.Estado()}\n");
            }
        }
    }

    //  programa
    class Program
    {
        static void Main(string[] args)
        {
            RegistroNotas registro = new RegistroNotas();
            string opcion;

            do
            {
                Console.WriteLine("===== SISTEMA DE REGISTRO DE NOTAS =====");
                Console.WriteLine("1. Agregar alumno");
                Console.WriteLine("2. Mostrar registros");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        registro.AgregarAlumno();
                        break;
                    case "2":
                        registro.MostrarRegistros();
                        break;
                    case "3":
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.\n");
                        break;
                }

            } while (opcion != "3");
        }
    }
}

