using System;
using System.Collections.Generic;

namespace CajeroLitePOO.Entidades
{
    // -------------------- CLASE CUENTA --------------------
    public class Cuenta
    {
        public string NumeroCuenta { get; set; }
        public decimal Saldo { get; private set; }

        public Cuenta(decimal saldoInicial)
        {
            if (saldoInicial < 0)
                throw new ArgumentException("El saldo inicial no puede ser negativo.");
            Saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto a depositar debe ser mayor que cero.");
            Saldo += monto;
        }

        public bool Retirar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto a retirar debe ser mayor que cero.");
            if (monto > Saldo)
                return false;
            Saldo -= monto;
            return true;
        }

        public decimal ConsultarSaldo() => Saldo;
    }
}
        