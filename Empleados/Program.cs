using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Empleados.Clases;
namespace Empleados
{
    internal class Program
    {
        /// <summary>
        /// Gutierrez Ruiz Evelyn Pamela 17/03/2026
        /// Esta clase es un sistema de empleados que permite mostrar una lista de empleados predefinidos, agregar nuevos empleados a una lista, buscar empleados por ID o departamento, y mostrar todos los empleados en la lista
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Empleado[] empleadosFijjo = new Empleado[]
            {
                new Empleado { Id = 1, Nombre = "Ana López", Departamento = "Ventas", Sueldo = 25000 },
                new Empleado { Id = 2, Nombre = "Luis Martínez", Departamento = "Sistemas", Sueldo = 30000 },
                new Empleado { Id = 3, Nombre = "Carla Gómez", Departamento = "Recursos Humanos", Sueldo = 28000 }
            };

            List<Empleado> listaEmpleados = new List<Empleado>(empleadosFijjo);
            int sigId = 4;

            int opcion;
            do
            {
              
                Console.WriteLine("\n--- SISTEMA DE EMPLEADOS ---");
                Console.WriteLine("1. Mostrar empleados predefinidos");
                Console.WriteLine("2. Agregar nuevo empleado");
                Console.WriteLine("3. Buscar empleado por ID");
                Console.WriteLine("4. Buscar empleados por Departamento");
                Console.WriteLine("5. Mostrar todos los empleados de la lista");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingresa solo los numeros del menu");
                    opcion = 0;
                }


                switch (opcion)
                {
                    case 1:
                       MostrarEmpleadosFijos(empleadosFijjo);
                        break;

                    case 2:

                        AgregarEmpleado(listaEmpleados, ref sigId);
                        break;

                    case 3:
                        BuscarEmpleadoPorId(listaEmpleados);
                        break;

                    case 4:
                        BuscarEmpleadosPorDepartamento(listaEmpleados);
                        break;

                    case 5:
                        MostrarEmpleadosLista(listaEmpleados);
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del programa... Gracias por usar este sistema");
                        break;

                    default:
                        Console.WriteLine("Opción no válida, intente de nuevo.");
                        break;
                }

            } while (opcion != 6);
        }

        static void MostrarEmpleadosFijos(Empleado[] empleadosFijjo)
        {

            Console.WriteLine("\nEmpleados predefinidos:");
            foreach (var emp in empleadosFijjo)
            {
                emp.mostrarInfo();
            }

        }

        static void AgregarEmpleado(List<Empleado> listaEmpleados, ref int sigId)
        {
            Empleado nuevo = new Empleado();
            nuevo.Id = sigId++;
            Console.Write("Ingrese el nombre: ");
            nuevo.Nombre = Console.ReadLine();
            Console.Write("Ingrese el departamento: ");
            nuevo.Departamento = Console.ReadLine();
            Console.Write("Ingrese el sueldo: ");
            double sueldo;
            while (!double.TryParse(Console.ReadLine(), out sueldo))
            {
                Console.WriteLine("Entrada inválida. Por favor ingrese un número válido para el sueldo:");
            }
            nuevo.Sueldo = sueldo;

            listaEmpleados.Add(nuevo);
            Console.WriteLine("Empleado agregado exitosamente.");
        }

        static void BuscarEmpleadoPorId(List<Empleado> listaEmpleados)
        {
            Console.Write("Ingrese el ID a buscar: ");
            int idBuscar;
            if (!int.TryParse(Console.ReadLine(), out idBuscar))
            {
                Console.WriteLine("Error: Debe ingresar un número válido.");
                return;
            }
            Empleado empEncontrado = listaEmpleados.Find(e => e.Id == idBuscar);
            if (empEncontrado != null)
                empEncontrado.mostrarInfo();
            else
                Console.WriteLine("Empleado no encontrado.");

        }

        static void BuscarEmpleadosPorDepartamento(List<Empleado> listaEmpleados)
        {
            Console.Write("Ingrese el departamento a buscar: ");
            string depBuscar = Console.ReadLine();
            List<Empleado> empDepto = listaEmpleados.FindAll(e => e.Departamento.Equals(depBuscar, StringComparison.OrdinalIgnoreCase));
            if (empDepto.Count > 0)
            {
                Console.WriteLine($"\nEmpleados en {depBuscar}:");
                foreach (var e in empDepto)
                    e.mostrarInfo();
            }
            else
                Console.WriteLine("No se encontraron empleados en ese departamento.");
        }

        static void MostrarEmpleadosLista(List<Empleado> listaEmpleados)
        {
            Console.WriteLine("\nEmpleados en la lista:");
            foreach (var emp in listaEmpleados)
            {
                emp.mostrarInfo();
            }

           
        }
    }
}

