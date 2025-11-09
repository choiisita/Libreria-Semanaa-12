using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria_Semana_12
{
    internal class Libreria
    {
        private string[] nombresLibros = new string[0];
        private decimal[] preciosLibros = new decimal[0];

        public void Registrar()
        {
            Console.WriteLine("\n--- REGISTRO DE LIBRO ---");
            Console.Write("Ingrese nombre del libro: ");
            string nombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            if (Array.Exists(nombresLibros, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Ya existe un libro con ese nombre.");
                return;
            }

            Console.Write("Ingrese el precio del libro: ");
            string precioStr = Console.ReadLine()?.Trim();
            if (!decimal.TryParse(precioStr, out decimal precio))
            {
                Console.WriteLine("Precio inválido. Debe ser numérico.");
                return;
            }

            if (precio < 0 || precio > 1000)
            {
                Console.WriteLine("El precio debe ser positivo y no mayor a 1000.");
                return;
            }

            Array.Resize(ref nombresLibros, nombresLibros.Length + 1);
            Array.Resize(ref preciosLibros, preciosLibros.Length + 1);

            nombresLibros[nombresLibros.Length - 1] = nombre;
            preciosLibros[preciosLibros.Length - 1] = precio;

            Console.WriteLine("Libro registrado correctamente.");
        }

        public void Mostrar()
        {
            Console.WriteLine("\n--- LISTA DE LIBROS ---");

            if (nombresLibros.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            for (int i = 0; i < nombresLibros.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nombresLibros[i]} - S/ {preciosLibros[i]:0.00}");
            }
        }

        public void Modificar()
        {
            Console.WriteLine("\n--- MODIFICAR LIBRO ---");
            Console.Write("Ingrese el nombre del libro que desea modificar: ");
            string nombre = Console.ReadLine()?.Trim();

            int index = Array.FindIndex(nombresLibros, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Console.WriteLine("No se encontró el libro especificado.");
                return;
            }

            Console.Write("Ingrese el nuevo nombre del libro: ");
            string nuevoNombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nuevoNombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            if (Array.Exists(nombresLibros, n => n.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase)) &&
                !nombresLibros[index].Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Ya existe un libro con ese nombre.");
                return;
            }

            Console.Write("Ingrese el nuevo precio: ");
            string precioStr = Console.ReadLine()?.Trim();
            if (!decimal.TryParse(precioStr, out decimal nuevoPrecio))
            {
                Console.WriteLine("Precio inválido.");
                return;
            }

            if (nuevoPrecio < 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine("El precio debe ser positivo y no mayor a 1000.");
                return;
            }

            nombresLibros[index] = nuevoNombre;
            preciosLibros[index] = nuevoPrecio;

            Console.WriteLine("Libro modificado correctamente.");
        }

        public void Eliminar()
        {
            Console.WriteLine("\n--- ELIMINAR LIBRO ---");
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nombre = Console.ReadLine()?.Trim();

            int index = Array.FindIndex(nombresLibros, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Console.WriteLine("No se encontró el libro especificado.");
                return;
            }

            string[] nuevosNombres = new string[nombresLibros.Length - 1];
            decimal[] nuevosPrecios = new decimal[preciosLibros.Length - 1];

            int j = 0;
            for (int i = 0; i < nombresLibros.Length; i++)
            {
                if (i != index)
                {
                    nuevosNombres[j] = nombresLibros[i];
                    nuevosPrecios[j] = preciosLibros[i];
                    j++;
                }
            }

            nombresLibros = nuevosNombres;
            preciosLibros = nuevosPrecios;

            Console.WriteLine("Libro eliminado correctamente.");
        }
    }
}
