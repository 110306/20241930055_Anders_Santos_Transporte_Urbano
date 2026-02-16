using System;
using System.Collections.Generic;
using System.Text;

namespace Transporte_Urbano
{
    abstract class Vehiculo
    {
        //Atributos.
        private string placa;
        private int capacidadPasajeros;
        private double velocidadMaxima;
        protected double kilometrosRecorridos;

        public Vehiculo(string placa, int capacidad, double velocidad)
        {
            this.placa = placa;
            this.capacidadPasajeros = capacidad;
            this.velocidadMaxima = velocidad;
            kilometrosRecorridos = 0;
        }

        public void RecorrerKilometros(double km)
        {
            kilometrosRecorridos += km;
        }

        public abstract double CalcularCostoViaje();
        public abstract void MostrarInformacion();

        protected string InfoBase()
        {
            return $"Placa: {placa}, Capacidad: {capacidadPasajeros}, Velocidad Máx: {velocidadMaxima} km/h, Km recorridos: {kilometrosRecorridos}";
        }
    }
}
