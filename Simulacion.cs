using System;
using System.Collections.Generic;
using System.Threading;

namespace MonoprocesadorSimulacion
{

    // Anthony Urbaez - 2023-134
    public class Tarea
    {
        public string Nombre { get; set; }
        public int Duracion { get; set; }

        public Tarea(string nombre, int duracion)
        {
            Nombre = nombre;
            Duracion = duracion;
        }

        public void Ejecutar()
        {
            Console.WriteLine($"Iniciando tarea de: {Nombre}");
            Thread.Sleep(Duracion * 1000);
            
            Console.WriteLine("Tarea Fonalizada");
            Console.WriteLine();
        }
    }

    class Monoprocesador
    {
        private List<Tarea> cola_tareas;

        public Monoprocesador()
        {
            cola_tareas = new List<Tarea>();
        }

        public void AgregarTarea(Tarea tarea)
        {
            cola_tareas.Add(tarea);
            Console.WriteLine($"La tarea {tarea.Nombre} se a agregado.");
        }

        public void EjecutarTareas()
        {
            Console.WriteLine("\n=== EJECUTANDO TAREAS===\n");

            foreach (Tarea tarea in cola_tareas)
            {
                tarea.Ejecutar();
            }

            Console.WriteLine("Todas las tareas han sido completadas.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Monoprocesador cpu = new Monoprocesador();
            Console.WriteLine("====== SIMULACION DE UN MONOPROCESADOR ======");

            Console.WriteLine();
            Console.Write("¿Cuántas tareas desea agregar?: ");
            int cantidad = int.Parse(Console.ReadLine());

            for (int i = 1; i <= cantidad; i++)
            {

                Console.WriteLine();
                Console.WriteLine($"Tarea #{i}");

                Console.Write("Nombre de la tarea: ");
                string nombre = Console.ReadLine();

                Console.Write("Duración (segundos): ");
                int duracion = int.Parse(Console.ReadLine());

                cpu.AgregarTarea(new Tarea(nombre, duracion));
            }

            cpu.EjecutarTareas();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}