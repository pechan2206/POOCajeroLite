using System;
using System.Collections.Generic;

namespace POOCajeroLite2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instancia de utilidades
            Utilidades util = new Utilidades();

            // Mostrar encabezado inicial
            util.MostrarEncabezado("SIMULADOR DE CAJERO AUTOMÁTICO");

            // Crear usuarios de ejemplo
            Usuario user1 = new Usuario("001", "1234", "Juan Pérez", new Cuenta(150000));
            Usuario user2 = new Usuario("002", "5678", "María Gómez", new Cuenta(300000));

            // Diccionario de usuarios registrados
            Dictionary<string, Usuario> usuarios = new Dictionary<string, Usuario>
            {
                { user1.IdUsuario, user1 },
                { user2.IdUsuario, user2 }
            };

            // Crear el cajero con los usuarios disponibles
            Cajero cajero = new Cajero(usuarios);

            // --- INICIO DE SESIÓN ---
            bool sesionIniciada = false;
            int intentos = 0;
            const int maxIntentos = 3;

            while (!sesionIniciada && intentos < maxIntentos)
            {
                util.MostrarEncabezado("INICIO DE SESIÓN");

                Console.Write("Ingrese su ID de usuario: ");
                string id = Console.ReadLine()?.Trim();

                Console.Write("Ingrese su PIN: ");
                string pin = Console.ReadLine()?.Trim();

                sesionIniciada = cajero.IniciarSesion(id, pin);

                if (!sesionIniciada)
                {
                    intentos++;
                    Console.WriteLine($"\nIntento {intentos} de {maxIntentos}");
                    util.Pausar();
                }
            }

            if (!sesionIniciada)
            {
                Console.WriteLine("\nDemasiados intentos fallidos. El sistema se cerrará.");
                return;
            }

            // --- MENÚ PRINCIPAL ---
            cajero.MostrarMenu();

            // Fin de la sesión
            cajero.CerrarSesion();
        }
    }
}
