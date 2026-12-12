using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace OOP
{
    internal class Association
    {
        static void Main5(string[] args)
        {
            Engine e = new Engine() { cc = 2000 };
            Car c = new Car() { Color = "Black", Make = "Toyota", engine = e };
            c.StartCar();

            Car c1 = new Car() { Color = "Silver", Make = "Honda", engine = new Engine() { cc = 1600 } };
            c1.StartCar();

        }
        public class Engine
        {
            public int cc { get; set; }
            public Engine()
            {
            }
            public Engine(int cc)
            {
                this.cc = cc;
            }
            public void StartEngine()
            {
                Console.WriteLine($"Engine with {cc} cc started.");
            }
        }
        public class Car
        {
            public string Color { get; set; }
            public string Make { get; set; }
            public Engine engine { get; set; }

            public Car()
            {
            }
            public Car(string color,string make ,Engine engine)
            {

                this.Color=color;
                this.Make=make;
                this.engine = engine;
            }
            public void StartCar()
            {
                Console.WriteLine($"Car Color: {Color} Car Company {Make} ");
                engine.StartEngine();
            }
        }
        
    }
}
