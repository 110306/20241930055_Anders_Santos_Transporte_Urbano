using System;
using System.Collections.Generic;
using System.Text;

namespace Transporte_Urbano
{
    class Taxi : Vehiculo
    {
        private double tarifaBase;
        private double tarifaPorKm;

        public Taxi(string placa, int capacidad, double velocidad, double baseTarifa, double tarifaKm)
            : base(placa, capacidad, velocidad)
        {
            tarifaBase = baseTarifa;
            tarifaPorKm = tarifaKm;
        }

        public override double CalcularCostoViaje()
        {
            return tarifaBase + (kilometrosRecorridos * tarifaPorKm);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("TAXI");
            Console.WriteLine(InfoBase());
            Console.WriteLine($"Costo total: {CalcularCostoViaje():C}");
            Console.WriteLine();
        }
    }
}
