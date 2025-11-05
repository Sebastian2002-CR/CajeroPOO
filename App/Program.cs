using CajeroLitePOO.Entidades;
using System;
using System.Collections.Generic;

namespace CajeroLitePOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cuenta1 = new Cuenta(500000m);
            var usuario1 = new Usuario("1001", "1234", "Sergio Cano", cuenta1);

            var usuarios = new List<Usuario> { usuario1 };
            var cajero = new Cajero(usuarios);

            cajero.Iniciar();

            Console.WriteLine("\nGracias por usar CajeroLitePOO. ¡Hasta pronto!");
        }
    }
}
