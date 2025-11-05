using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO.Entidades
{
    internal class Utilidades
    {
        // 🔹 Muestra un encabezado formateado
        public static void MostrarEncabezado(string titulo)
        {
            Console.Clear();
            Console.WriteLine("=====================================");
            Console.WriteLine($"       {titulo.ToUpper()}");
            Console.WriteLine("=====================================\n");
        }

        // 🔹 Validar entrada numérica (decimal)
        public static decimal LeerMonto(string mensaje)
        {
            decimal monto;
            bool valido;

            do
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine();
                valido = decimal.TryParse(entrada, out monto) && monto > 0;

                if (!valido)
                    Console.WriteLine("❌ Por favor, ingrese un monto válido (mayor que cero).");

            } while (!valido);

            return monto;
        }

        // 🔹 Validar texto no vacío
        public static string LeerTexto(string mensaje)
        {
            string texto;
            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(texto))
                    Console.WriteLine("❌ El valor no puede estar vacío.");

            } while (string.IsNullOrWhiteSpace(texto));

            return texto.Trim();
        }

        // 🔹 Mostrar mensaje genérico de error o éxito
        public static void MostrarMensaje(string mensaje, bool esExitoso = true)
        {
            if (esExitoso)
                Console.ForegroundColor = ConsoleColor.Green;
            else
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(mensaje);
            Console.ResetColor();
        }
    }
}
    

