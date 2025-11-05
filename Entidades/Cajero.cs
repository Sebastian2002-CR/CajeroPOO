using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO.Entidades
{
    public class Cajero
    {
        private List<Usuario> Usuarios { get; set; }
        private Usuario UsuarioActual { get; set; }

        public Cajero(List<Usuario> usuarios)
        {
            Usuarios = usuarios ?? new List<Usuario>();
        }

        public void Iniciar()
        {
            Console.Clear();
            Console.WriteLine("=== Inicio de Sesión ===");

            Console.Write("Ingrese su documento: ");
            string documento = Console.ReadLine();

            Console.Write("Ingrese su PIN: ");
            string pin = Console.ReadLine();

            if (IniciarSesion(documento, pin))
                MostrarMenu();
            else
                Console.WriteLine("❌ No se pudo iniciar sesión.");
        }

        public bool IniciarSesion(string documento, string pin)
        {
            foreach (var usuario in Usuarios)
            {
                if (usuario.Documento == documento && usuario.ValidarAcceso(pin))
                {
                    UsuarioActual = usuario;
                    Console.WriteLine($"✅ Bienvenido, {UsuarioActual.Nombre}!");
                    return true;
                }
            }
            Console.WriteLine("❌ Usuario o PIN incorrectos.");
            return false;
        }

        public void CerrarSesion()
        {
            if (UsuarioActual != null)
            {
                Console.WriteLine($"👋 Hasta luego, {UsuarioActual.Nombre}.");
                UsuarioActual = null;
            }
        }

        private void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n===== MENÚ PRINCIPAL =====");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Cerrar sesión");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                    opcion = 0;

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine($"💰 Saldo disponible: {UsuarioActual.CuentaAsociada.ConsultarSaldo():C}");
                        break;
                    case 2:
                        Depositar();
                        break;
                    case 3:
                        Retirar();
                        break;
                    case 4:
                        CambiarPin();
                        break;
                    case 5:
                        CerrarSesion();
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (UsuarioActual != null);
        }

        private void Depositar()
        {
            Console.Write("Ingrese monto a depositar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                UsuarioActual.CuentaAsociada.Depositar(monto);
                Console.WriteLine("✅ Depósito realizado con éxito.");
            }
            else
                Console.WriteLine("❌ Monto inválido.");
        }

        private void Retirar()
        {
            Console.Write("Ingrese monto a retirar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                bool exito = UsuarioActual.CuentaAsociada.Retirar(monto);
                Console.WriteLine(exito ? "✅ Retiro exitoso." : "❌ Fondos insuficientes.");
            }
            else
                Console.WriteLine("❌ Monto inválido.");
        }

        private void CambiarPin()
        {
            Console.Write("Ingrese su PIN actual: ");
            string pinActual = Console.ReadLine();

            Console.Write("Ingrese su nuevo PIN: ");
            string pinNuevo = Console.ReadLine();

            bool cambio = UsuarioActual.CambiarPin(pinActual, pinNuevo);
            Console.WriteLine(cambio ? "✅ PIN actualizado correctamente." : "❌ Error al cambiar el PIN.");
        }
    }
}

