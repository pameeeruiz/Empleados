using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empleados.Clases
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 17/03/2026
    /// Esta clase representa a un empleado con propiedades como Id, Nombre, Departamento y Sueldo
    /// </summary>
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Departamento { get; set; }
        public double Sueldo { get; set; }

        public void mostrarInfo()
        {
            Console.WriteLine($"Id: {Id}, Nombre: {Nombre}, Departamento: {Departamento}, Sueldo: {Sueldo}");
        }
    }
}
