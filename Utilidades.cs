using System;


    internal class Utilidades
{
    // Muestra un título o encabezado en consola
    public void MostrarEncabezado(string titulo)
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine($"     {titulo.ToUpper()}");
        Console.WriteLine("========================================");
    }

    // Valida que una entrada sea un número decimal positivo
    public bool LeerMonto(decimal monto)
    {
        if (monto <= 0m)
        {
            Console.WriteLine("MONTO DEBE SER MAYOR A CERO");
            return false;
        }

        if (monto % 10m != 0m)
        {
            Console.WriteLine("MONTO DEBE SER MULTIPLO DE 10");
            return false;
        }
        return true;
    }

    // Lee una cadena de texto no vacía
    public string LeerTexto(string mensaje)
    {
        string texto;
        do
        {
            Console.Write($"{mensaje}: ");
            texto = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(texto))
                return texto;

            Console.WriteLine("Entrada vacía. Intente nuevamente.");
        } while (true);
    }

    // Confirmación tipo “sí o no”
    public bool ConfirmarAccion(string mensaje)
    {
        Console.Write($"{mensaje} (s/n): ");
        string respuesta = Console.ReadLine()?.ToLower();

        return respuesta == "s" || respuesta == "si";
    }

    // Pausar ejecución hasta que el usuario presione una tecla
    public void Pausar()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}
