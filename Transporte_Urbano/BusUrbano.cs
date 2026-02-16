using System;
using System.Collections.Generic;
using System.Text;

namespace Transporte_Urbano
{
    class BusUrbano : Vehiculo
    {
        private double tarifaPorKm;

        public BusUrbano(string placa, int capacidad, double velocidad, double tarifaKm)
            : base(placa, capacidad, velocidad)
        {
            tarifaPorKm = tarifaKm;
        }

        public override double CalcularCostoViaje()
        {
            return kilometrosRecorridos * tarifaPorKm;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("BUS URBANO");
            Console.WriteLine(InfoBase());
            Console.WriteLine($"Costo total: {CalcularCostoViaje():C}");
            Console.WriteLine();
        }
    }
}
