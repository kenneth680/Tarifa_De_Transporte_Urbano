using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
    public abstract class Vehiculo
        {
            private string placa;
            private int capacidadPasajeros;
            private double velocidadMaxima;
            private double kilometrosRecorridos;

            public Vehiculo(string placa, int capacidadPasajeros, double velocidadMaxima)
            {
                this.placa = placa;
                this.capacidadPasajeros = capacidadPasajeros;
                this.velocidadMaxima = velocidadMaxima;
                this.kilometrosRecorridos = 0;
            }

            public string GetPlaca()
            {
                return placa;
            }

            public int GetCapacidadPasajeros()
            {
                return capacidadPasajeros;
            }

            public double GetVelocidadMaxima()
            {
                return velocidadMaxima;
            }

            public double GetKilometrosRecorridos()
            {
                return kilometrosRecorridos;
            }

            public void RecorrerKilometros(double km)
            {
                kilometrosRecorridos += km;
                Console.WriteLine($"{placa} recorrió {km} km. Total: {kilometrosRecorridos} km");
            }

            public abstract double CalcularCostoViaje();
            public abstract void MostrarInformacion();
        }
    
}
