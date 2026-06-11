using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio5
{
    class Program
    {
        static void Main(string[] args)
        {
            // Arreglo para guardar las temperaturas de 7 días
            double[] temperaturas = new double[7];

            // Variable para guardar el primer día encontrado
            int diaEncontrado = -1;

            // Ingreso de temperaturas
            for (int i = 0; i < 7; i++)
            {
                Console.Write("Ingrese temperatura del día " + (i + 1) + ": ");
                temperaturas[i] = double.Parse(Console.ReadLine());
            }

            // Buscar la primera temperatura mayor a 30 °C
            for (int i = 0; i < 7; i++)
            {
                if (temperaturas[i] > 30 && diaEncontrado == -1)
                {
                    diaEncontrado = i;
                }
            }

            // Mostrar resultado
            if (diaEncontrado != -1)
            {
                Console.WriteLine("Primera alerta en día " + (diaEncontrado + 1));
            }
            else
            {
                Console.WriteLine("No hubo alerta de temperatura");
            }
        }
    }
}
