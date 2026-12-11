using System;
using System.Collections.Generic;
using System.Text;

namespace OOP
{
    internal class ClassHierarchy
    {
        public class Vehicle
        {
            public string vehicleType { get; set; }
            public Vehicle(string vehicleType)
            {
                this.vehicleType = vehicleType;
            }
            public void displayVehicle()
            {
                Console.WriteLine($"Vehicle Type: {vehicleType}");
            }
        }
        public class Car: Vehicle
        {
            public string Brand { get; set; }
            public Car(string vehicleType, string Brand) : base(vehicleType)
            {
                this.Brand = Brand;
            }
            public void displayCar()
            {
                displayVehicle();
                Console.WriteLine($"Car Brand: {Brand}");
            }
        }
        public class ElectricCar : Car
        {
            public int BatteryCapacity { get; set; }
            public ElectricCar(string vehicleType, string Brand, int BatteryCapacity) : base(vehicleType, Brand)
            {
                this.BatteryCapacity = BatteryCapacity;
            }
            public void displayElectricCar()
            {
                displayCar();
                Console.WriteLine($"Battery Capacity: {BatteryCapacity} kWh");
            }

        }
        static void Main33(string[] args)
        {
            ElectricCar evcar=new ElectricCar("Car", "Tesla", 100);
            evcar.displayElectricCar();
            
        }
    }
}
