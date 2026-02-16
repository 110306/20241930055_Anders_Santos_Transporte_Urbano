using System;
using Transporte_Urbano;

class Program
{
    static void Main()
    {
        // Nombre: Anders Daniel Santos
        // Cuenta: 20241930055

        BusUrbano bus = new BusUrbano("BUS-123", 40, 80, 5);
        Taxi taxi = new Taxi("TAX-456", 4, 120, 30, 8);
        BicicletaElectrica bici = new BicicletaElectrica("BICI-789", 1, 35, 2);

        // Primer viaje: 10 km
        bus.RecorrerKilometros(10);
        taxi.RecorrerKilometros(10);
        bici.RecorrerKilometros(10);

        // Segundo viaje: 30 km
        bus.RecorrerKilometros(30);
        taxi.RecorrerKilometros(30);
        bici.RecorrerKilometros(30);

        Console.WriteLine("=== RESULTADOS DE VIAJES ===\n");

        bus.MostrarInformacion();
        taxi.MostrarInformacion();
        bici.MostrarInformacion();

        Console.ReadLine();
    }
}
