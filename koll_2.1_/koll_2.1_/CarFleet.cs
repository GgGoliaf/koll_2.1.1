using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace koll_2._1_
{
    internal class CarFleet
    {
        public string Name { get; set; }
        public List<Car> Cars { get; set; }

        public CarFleet(string name)
        {
            Name = name;
            Cars = new List<Car>();
        }

        public void AddCar(Car car)
        {
            Cars.Add(car);
        }

        public int Count(Predicate<Car> filter)
        {
            int count = 0;

            foreach (Car car in Cars)
            {
                if (filter(car))
                {
                    count++;
                }
            }

            return count;
        }

        public override string ToString()
        {
            string result = $"Автопарк: {Name}\n";

            for (int i = 0; i < Cars.Count; i++)
            {
                result += $"{i + 1}. {Cars[i]}\n";
            }

            return result.TrimEnd();
        }
    }
}
