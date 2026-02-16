using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
    public class Taxi : Vehiculo
    {
        private double tarifaBase;
        private double tarifaPorKm;

        public Taxi(string placa, int capacidadPasajeros, double velocidadMaxima, double tarifaBase, double tarifaPorKm)
            : base(placa, capacidadPasajeros, velocidadMaxima)
        {
            this.tarifaBase = tarifaBase;
            this.tarifaPorKm = tarifaPorKm;
        }

        public override double CalcularCostoViaje()
        {
            return tarifaBase + (GetKilometrosRecorridos() * tarifaPorKm);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("\n============ TAXI =============");
            Console.WriteLine($"Placa: {GetPlaca()}");
            Console.WriteLine($"Capacidad: {GetCapacidadPasajeros()} pasajeros");
            Console.WriteLine($"Velocidad Máxima: {GetVelocidadMaxima()} km/h");
            Console.WriteLine($"Tarifa Base: L.{tarifaBase}");
            Console.WriteLine($"Tarifa por Km: L.{tarifaPorKm}");
            Console.WriteLine($"Kilómetros Recorridos: {GetKilometrosRecorridos()} km");
            Console.WriteLine($"COSTO TOTAL: L.{CalcularCostoViaje():F2}");
            Console.WriteLine("================================");
        }
    }
}
