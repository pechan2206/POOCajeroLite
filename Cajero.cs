using System;
using System.Collections.Generic;

    class Cajero
    {
        private Dictionary<string, Usuario> _Usuarios;
        private Usuario _UsuarioActual;
        



        public Cajero(Dictionary<string, Usuario> usuarios)
        {
            _Usuarios = usuarios;
        }

        // --- Iniciar sesión ---
        public bool IniciarSesion(string idUsuario, string pin)
        {
            if (_Usuarios.ContainsKey(idUsuario))
            {
                Usuario usuario = _Usuarios[idUsuario];
                if (usuario.VerificarPin(pin))
                {
                    _UsuarioActual = usuario;
                    Console.WriteLine($"\nBienvenido, {usuario.Nombre}");
                    return true;
                }
            }

            Console.WriteLine("\nUsuario o PIN incorrecto.");
            return false;
        }

        // --- Cerrar sesión ---
        public void CerrarSesion()
        {
        Console.WriteLine("Hasta luego");
        Environment.Exit(0);
    }

    // --- Menú principal ---
    public void MostrarMenu()
        {

        while (true)
            {
                Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Cerrar sesión");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": ConsultarSaldo(); break;
                    case "2": Depositar(); break;
                    case "3": Retirar(); break;
                    case "4": CambiarPin(); break;
                    case "5": CerrarSesion(); break;
                    default: Console.WriteLine("Opción no válida."); break;
                }
            }
        }

        // --- Operaciones ---
        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo actual: ${_UsuarioActual.Cuenta.Saldo:F2}");
        }

        public void Depositar()
        {
            Console.Write("Ingrese el monto a depositar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                _UsuarioActual.Cuenta.Deposito(monto);
                Console.WriteLine("Depósito exitoso.");
            }
            else Console.WriteLine("Monto inválido.");
        }

        public void Retirar()
        {
            Console.Write("Ingrese el monto a retirar: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal monto))
            {
                if (_UsuarioActual.Cuenta.Retiro(monto))
                    Console.WriteLine("Retiro exitoso.");
                else
                    Console.WriteLine("Fondos insuficientes.");
            }
            else Console.WriteLine("Monto inválido.");
        }

    public void CambiarPin() 
    {
        Console.Write("Ingrese el nuevo PIN: ");
        string nuevoPin = Console.ReadLine();
        if (_UsuarioActual.CambiarPin(nuevoPin))
        {
            Console.WriteLine("PIN cambiado con éxito.");

        }
        else
        {
            Console.WriteLine("Error al cambiar el PIN.");
        }
    }
    }
