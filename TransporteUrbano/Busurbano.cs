using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
   
        public class BusUrbano : Vehiculo
        {
            private double tarifaPorKm;

            public BusUrbano(string placa, int capacidadPasajeros, double velocidadMaxima, double tarifaPorKm)
                : base(placa, capacidadPasajeros, velocidadMaxima)
            {
                this.tarifaPorKm = tarifaPorKm;
            }

            public override double CalcularCostoViaje()
            {
                return GetKilometrosRecorridos() * tarifaPorKm;
            }

            public override void MostrarInformacion()
            {
                Console.WriteLine("\n========== BUS URBANO ==========");
                Console.WriteLine($"Placa: {GetPlaca()}");
                Console.WriteLine($"Capacidad: {GetCapacidadPasajeros()} pasajeros");
                Console.WriteLine($"Velocidad Máxima: {GetVelocidadMaxima()} km/h");
                Console.WriteLine($"Tarifa por Km: L.{tarifaPorKm}");
                Console.WriteLine($"Kilómetros Recorridos: {GetKilometrosRecorridos()} km");
                Console.WriteLine($"COSTO TOTAL: L.{CalcularCostoViaje():F2}");
                Console.WriteLine("================================");
            }
        }
    
}
