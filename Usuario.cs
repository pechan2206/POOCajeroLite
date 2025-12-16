using System;
using POOCajeroLite2;


    internal class Usuario
    {
        private string _IdUsuario;
        private string _Pin;
        private string _Nombre;
        private Cuenta _CuentaUsuario;

    public Usuario() { }
        // Constructor
        public Usuario(string idUsuario, string pin, string nombre, Cuenta cuentaUsuario)
        {
            _IdUsuario = idUsuario;
            _Pin = pin;
            _Nombre = nombre;
            _CuentaUsuario = cuentaUsuario;
        }

        // Propiedades públicas (encapsuladas)
        public string IdUsuario
        {
            get => _IdUsuario;
            set => _IdUsuario = value;
        }

        public string Nombre
        {
            get => _Nombre;
            set => _Nombre = value;
        }

        // PIN no se debe mostrar ni cambiar directamente
        public string Pin
        {
            private get => _Pin;
            set => _Pin = value;
        }

        // Propiedad para acceder a la cuenta del usuario
        public Cuenta Cuenta
        {
            get => _CuentaUsuario;
            set => _CuentaUsuario = value;
        }

        // Verificar si el PIN ingresado es correcto
        public bool VerificarPin(string pin)
        {
            return _Pin == pin;
        }

        // Cambiar PIN con validación
        public bool CambiarPin(string nuevoPin)
        {
            if (_Pin == nuevoPin)
            {
                Console.WriteLine("El nuevo PIN no puede ser igual al actual.");
                return false;
            }

            _Pin = nuevoPin;
            Console.WriteLine("PIN cambiado correctamente.");
            return true;
        }
    }
    
