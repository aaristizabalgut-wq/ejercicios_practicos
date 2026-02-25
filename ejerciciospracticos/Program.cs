using System;
using System.Collections.Generic;

class Cita
{
    public DateTime FechaHora { get; set; }
    public string NombreCliente { get; set; }
    public string Motivo { get; set; }

    public override string ToString()
    {
        return $"Cliente: {NombreCliente}, Fecha y Hora: {FechaHora}, Motivo: {Motivo}";
    }
}

class SistemaCitas
{
    static List<Cita> listaCitas = new List<Cita>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Sistema de Agendamiento de Citas ---");
            Console.WriteLine("1 - Agendar cita");
            Console.WriteLine("2 - Mostrar citas");
            Console.WriteLine("3 - Salir");
            Console.Write("Elige una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgendarCita();
                    break;
                case "2":
                    MostrarCitas();
                    break;
                case "3":
                    Console.WriteLine("Gracias por usar el sistema.");
                    return;
                default:
                    Console.WriteLine("Opción inválida. Intenta de nuevo.");
                    break;
            }
        }
    }

    static void AgendarCita()
    {
        Console.Write("Nombre del cliente: ");
        string nombre = Console.ReadLine();

        DateTime fechaHora;
        while (true)
        {
            Console.Write("Fecha y hora (dd/MM/yyyy HH:mm): ");
            string input = Console.ReadLine();
            if (DateTime.TryParseExact(input, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out fechaHora))
            {
                break;
            }
            else
            {
                Console.WriteLine("Formato inválido. Usa dd/MM/yyyy HH:mm");
            }
        }

        Console.Write("Motivo de la cita: ");
        string motivo = Console.ReadLine();

     
        foreach (var c in listaCitas)
        {
            if (c.FechaHora == fechaHora)
            {
                Console.WriteLine("Ya existe una cita en esa fecha y hora. Elige otro horario.");
                return;
            }
        }

        listaCitas.Add(new Cita { NombreCliente = nombre, FechaHora = fechaHora, Motivo = motivo });
        Console.WriteLine("Cita agendada con éxito.");
    }

    static void MostrarCitas()
    {
        if (listaCitas.Count == 0)
        {
            Console.WriteLine("No hay citas agendadas.");
            return;
        }

        listaCitas.Sort((x, y) => x.FechaHora.CompareTo(y.FechaHora));

        Console.WriteLine("\n--- Lista de Citas ---");
        foreach (var c in listaCitas)
        {
            Console.WriteLine(c);
        }
    }
}
