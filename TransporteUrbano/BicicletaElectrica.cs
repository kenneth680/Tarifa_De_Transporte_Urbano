using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
        public class BicicletaElectrica : Vehiculo
        {
            private double costoEnergiaPorKm;

            public BicicletaElectrica(string placa, int capacidadPasajeros, double velocidadMaxima, double costoEnergiaPorKm)
                : base(placa, capacidadPasajeros, velocidadMaxima)
            {
                this.costoEnergiaPorKm = costoEnergiaPorKm;
            }

            public override double CalcularCostoViaje()
            {
                return GetKilometrosRecorridos() * costoEnergiaPorKm;
            }

            public override void MostrarInformacion()
            {
                Console.WriteLine("\n===== BICICLETA ELÉCTRICA =====");
                Console.WriteLine($"Placa: {GetPlaca()}");
                Console.WriteLine($"Capacidad: {GetCapacidadPasajeros()} pasajero");
                Console.WriteLine($"Velocidad Máxima: {GetVelocidadMaxima()} km/h");
                Console.WriteLine($"Costo Energía por Km: L.{costoEnergiaPorKm}");
                Console.WriteLine($"Kilómetros Recorridos: {GetKilometrosRecorridos()} km");
                Console.WriteLine($"COSTO TOTAL: L.{CalcularCostoViaje():F2}");
                Console.WriteLine("================================");
            }
        }
    
}
