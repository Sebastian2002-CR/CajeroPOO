using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLitePOO.Entidades
{
    public class Usuario
    {
        public string Documento { get; set; }
        public string Nombre { get; set; }

        private string Pin { get; set; }
        public Cuenta CuentaAsociada { get; set; }

        public Usuario(string documento, string pin, string nombre, Cuenta cuenta)
        {
            Documento = documento;
            Pin = pin;
            Nombre = nombre;
            CuentaAsociada = cuenta;
        }

        public bool ValidarAcceso(string pinIngresado) => Pin == pinIngresado;

        public bool CambiarPin(string pinActual, string pinNuevo)
        {
            if (Pin == pinActual && !string.IsNullOrWhiteSpace(pinNuevo))
            {
                Pin = pinNuevo;
                return true;
            }
            return false;
        }
    }
}
