// See https://aka.ms/new-console-template for more information

using System;
using System.Linq;
using Exam.Context;
using Exam.Models;

namespace Exam
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new General_Context())
            {

                int opcion;
                do
                {
                    Console.Clear();
                    Console.WriteLine("Sistema CRUD para Clase1");
                    Console.WriteLine("1. Crear Clase1");
                    Console.WriteLine("2. Leer Clase1");
                    Console.WriteLine("3. Actualizar Clase1");
                    Console.WriteLine("4. Eliminar Clase1");
                    Console.WriteLine("0. Salir");
                    Console.Write("Seleccione una opción: ");
                    opcion = Convert.ToInt32(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            CrearClase1(context);
                            break;
                        case 2:
                            LeerClase1(context);
                            break;
                        case 3:
                            ActualizarClase1(context);
                            break;
                        case 4:
                            EliminarClase1(context);
                            break;
                        case 0:
                            Console.WriteLine("Saliendo...");
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                } while (opcion != 0);
            }
        }

        // Crear Clase
        static void CrearClase1(General_Context context)
        {
            Console.WriteLine("Ingrese el nombre de la Clase:");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese la ubicación:");
            string ubicacion = Console.ReadLine();
            Console.WriteLine("Ingrese el teléfono:");
            string telefono = Console.ReadLine();
            Console.WriteLine("Ingrese el horario de apertura:");
            string horarioApertura = Console.ReadLine();
            Console.WriteLine("Ingrese el horario de cierre:");
            string horarioCierre = Console.ReadLine();
            Console.WriteLine("Ingrese el email:");
            string email = Console.ReadLine();
            Console.WriteLine("Ingrese el nombre del encargado:");
            string encargado = Console.ReadLine();
            Console.WriteLine("Ingrese la cantidad de libros:");
            int cantidadLibros = Convert.ToInt32(Console.ReadLine());

            var nuevaClase = new Clase1(nombre, ubicacion, telefono, horarioApertura, horarioCierre, email, encargado, cantidadLibros);
            context.Clases.Add(nuevaClase);
            context.SaveChanges();
            Console.WriteLine("Clase creada exitosamente.");
        }

        

        // Leer Clase
        static void LeerClase1(General_Context context)
        {
            var clases = context.Clases.ToList();
            foreach (var Clases in clases)
            {
                Clases.Imprimir();
            }
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        

        // Actualizar Clase
        static void ActualizarClase1(General_Context context)
        {
            Console.WriteLine("Ingrese el ID de la Clase a actualizar:");
            int id = Convert.ToInt32(Console.ReadLine());
            var clase = context.Clases.Find(id);

            if (clase != null)
            {
                Console.WriteLine("Ingrese el nuevo nombre de la Clase:");
                clase.nombre = Console.ReadLine();
                Console.WriteLine("Ingrese la nueva ubicación:");
                clase.ubicacion = Console.ReadLine();
                // Puedes agregar más campos según sea necesario...

                context.SaveChanges();
                Console.WriteLine("Clase actualizada exitosamente.");
            }
            else
            {
                Console.WriteLine("Clase no encontrada.");
            }
        }

        

        // Eliminar Clase
        static void EliminarClase1(General_Context context)
        {
            Console.WriteLine("Ingrese el ID de la Clase a eliminar:");
            int id = Convert.ToInt32(Console.ReadLine());
            var clase = context.Clases.Find(id);

            if (clase != null)
            {
                context.Clases.Remove(clase);
                context.SaveChanges();
                Console.WriteLine("Clase eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("Clase no encontrada.");
            }
        }

       
    }
}
