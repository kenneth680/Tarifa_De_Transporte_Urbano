using System;
//Kenneth Edgardo Ramirez Alvarez-20241900233
namespace TransporteUrbano
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SISTEMA DE GESTIÓN DE TRANSPORTE URBANO");


            // Instanciar los tres tipos de vehículos
            BusUrbano bus = new BusUrbano("BUS-001", 40, 80, 5.50);
            Taxi taxi = new Taxi("TAX-789", 4, 120, 25.00, 12.00);
            BicicletaElectrica bici = new BicicletaElectrica("BIC-456", 1, 25, 2.00);

            Console.WriteLine("Vehículos creados exitosamente!\n");

            // PRIMER VIAJE: 10 KILÓMETROS
            Console.WriteLine("PRIMER VIAJE: 10 KILÓMETROS");

            bus.RecorrerKilometros(10);
            taxi.RecorrerKilometros(10);
            bici.RecorrerKilometros(10);

            Console.WriteLine("\n--- Estado después del primer viaje ---");
            bus.MostrarInformacion();
            taxi.MostrarInformacion();
            bici.MostrarInformacion();

            Console.WriteLine("\n\nPresiona ENTER para continuar al segundo viaje...");
            Console.ReadLine();

             // SEGUNDO VIAJE: 30 KILÓMETROS
            Console.WriteLine("\nSEGUNDO VIAJE: 30 KILÓMETROS");

            bus.RecorrerKilometros(30);
            taxi.RecorrerKilometros(30);
            bici.RecorrerKilometros(30);

            Console.WriteLine("\n--- Estado después del segundo viaje ---");
            bus.MostrarInformacion();
            taxi.MostrarInformacion();
            bici.MostrarInformacion();

            Console.WriteLine("\n");
            Console.WriteLine("RESUMEN FINAL");

            Console.WriteLine($"\nBus Urbano: {bus.GetKilometrosRecorridos()} km / L.{bus.CalcularCostoViaje():F2}");
            Console.WriteLine($"Taxi: {taxi.GetKilometrosRecorridos()} km / L.{taxi.CalcularCostoViaje():F2}");
            Console.WriteLine($"Bicicleta: {bici.GetKilometrosRecorridos()} km / L.{bici.CalcularCostoViaje():F2}");

            Console.WriteLine("\n\nPresiona ENTER para salir...");
            Console.ReadLine();
        }
    }
}