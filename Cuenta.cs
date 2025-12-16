using System;
using POOCajeroLite2;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


     public class Cuenta
    {
        private decimal _saldo;
    private Utilidades utilidades = new Utilidades();

    public Cuenta(decimal saldo)
        {
            _saldo = saldo;
        }


        public decimal Saldo
        {
            get => _saldo;
            set => _saldo = value;
        }

        public bool Retiro(decimal monto)
        {
            // Asumiendo que LeerMonto valida el monto y devuelve true si es válido
            if (!utilidades.LeerMonto(monto))
            {
                Console.WriteLine("Monto inválido");
                return false;
            }

            if (monto > Saldo)
            {
                Console.WriteLine("Monto superior al saldo disponible");
                return false;
            }

            Saldo -= monto;
            Console.WriteLine("Retiro realizado con éxito");
            return true;
        }

        public bool Deposito(decimal monto)
        {
            if (!utilidades.LeerMonto(monto))
            {
                Console.WriteLine("Monto inválido");
                return false;
            }

            Saldo += monto;
            Console.WriteLine("Depósito realizado con éxito");
            return true;
        }

        public decimal ConsultarSaldo()
        {
            return Saldo;
        }
    }

