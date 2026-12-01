using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace koll_2._1_
{
    public enum BodyType
    {
        Sedan,
        StationWagon,
        Hatchback,
        Limousine,
        SUV
    }

    internal class Car
    {
        private static int counter = 0;

        public string Brand { get; set; }
        public double MaxSpeed { get; set; }
        public double EnginePower { get; set; }
        public BodyType Body { get; set; }

        public Car()
        {
            Brand = ((char)('A' + counter)).ToString();
            counter++;

            MaxSpeed = 180;
            EnginePower = 120;
            Body = BodyType.Sedan;
        }

        public Car(string brand, double maxSpeed, double enginePower, BodyType body)
        {
            Brand = brand;
            MaxSpeed = maxSpeed;
            EnginePower = enginePower;
            Body = body;
        }

        public void Upgrade()
        {
            MaxSpeed *= 1.1;
            EnginePower *= 1.15;
        }

        public override string ToString()
        {
            return $"Марка: {Brand}, Кузов: {Body}, Макс. скорость: {MaxSpeed} км/ч, Мощность: {EnginePower} л.с.";
        }
    }
}
