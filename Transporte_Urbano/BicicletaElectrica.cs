using System;
using System.Collections.Generic;
using System.Text;

namespace Transporte_Urbano
{
    class BicicletaElectrica : Vehiculo
    {
        private double costoEnergiaPorKm;

        public BicicletaElectrica(string placa, int capacidad, double velocidad, double costoKm)
            : base(placa, capacidad, velocidad)
        {
            costoEnergiaPorKm = costoKm;
        }

        public override double CalcularCostoViaje()
        {
            return kilometrosRecorridos * costoEnergiaPorKm;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("BICICLETA ELÉCTRICA");
            Console.WriteLine(InfoBase());
            Console.WriteLine($"Costo total: {CalcularCostoViaje():C}");
            Console.WriteLine();
        }
    }
}
