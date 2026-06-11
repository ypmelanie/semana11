using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio6
{
    class Program
    {
        static void Main(string[] args)
        {
            // Arreglo para almacenar los precios de 5 productos
            double[] precios = new double[5];

            double buscado, nuevo;
            int posicion = -1;

            // Ingreso de precios
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Ingrese el precio del producto " + (i + 1) + ": ");
                precios[i] = double.Parse(Console.ReadLine());
            }

            // Precio a buscar
            Console.Write("Ingrese el precio a buscar: ");
            buscado = double.Parse(Console.ReadLine());

            // Búsqueda del precio
            for (int i = 0; i < 5; i++)
            {
                if (precios[i] == buscado)
                {
                    posicion = i;
                }
            }

            // Modificación del precio si fue encontrado
            if (posicion != -1)
            {
                Console.Write("Ingrese el nuevo precio: ");
                nuevo = double.Parse(Console.ReadLine());

                precios[posicion] = nuevo;

                Console.WriteLine("Precio actualizado");
            }
            else
            {
                Console.WriteLine("Precio no encontrado");
            }

            // Mostrar arreglo actualizado
            Console.WriteLine("\nLista de precios:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Índice " + (i+1) + ": " + precios[i]);
            }
        }
    }
}
