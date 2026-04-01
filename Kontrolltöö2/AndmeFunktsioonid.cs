using System;
using System.Collections.Generic;
using System.Text;

namespace Kontrolltöö2
{
    internal class AndmeFunktsioonid
    {


        public static void RiigiOtsing()
        {
            Dictionary<string, string> riigid = new Dictionary<string, string>()
        {
            {"EE", "Eesti"},
            {"FI", "Soome"},
            {"DE", "Saksamaa"}
        };

            Console.Write("Sisesta riigi kood: ");
            string kood = Console.ReadLine().ToUpper();

            if (riigid.ContainsKey(kood))
            {
                Console.WriteLine("Riik: " + riigid[kood]);
            }
            else
            {
                Console.Write("Riiki ei leitud. Sisesta riigi nimi: ");
                string nimi = Console.ReadLine();
                riigid.Add(kood, nimi);
            }

            Console.WriteLine("Kõik riigid:");
            foreach (var item in riigid)
            {
                Console.WriteLine(item.Key + " - " + item.Value);
            }
        }

       
        public static Tuple<int, double> LoeJaArvuta()
        {
            try
            {
                string text = File.ReadAllText("numbers.txt");
                string[] parts = text.Split(',');

                int sum = 0;

                foreach (string p in parts)
                {
                    sum += int.Parse(p);
                }

                double avg = (double)sum / parts.Length;

                return new Tuple<int, double>(sum, avg);
            }
            catch (Exception)
            {
                Console.WriteLine("Viga faili lugemisel!");
                return new Tuple<int, double>(0, 0);
            }
        }

        
        public static void ManageCars()
        {
            List<Auto> cars = new List<Auto>()
        {
            new Auto("Toyota", 5.5, 40),
            new Auto("BMW", 8.0, 15),
            new Auto("Audi", 6.5, 8)
        };

            Auto maxCar = cars[0];

            foreach (Auto car in cars)
            {
                if (car.CalculateRange() > maxCar.CalculateRange())
                {
                    maxCar = car;
                }
            }

            Console.WriteLine("Suurima läbisõiduga auto: " + maxCar.Model);

           
            Console.WriteLine("Vähe kütust:");
            foreach (Auto car in cars)
            {
                if (car.TankOnFuel < 10)
                {
                    Console.WriteLine(car.Model);
                }
            }

         
            using (StreamWriter sw = new StreamWriter("cars.txt"))
            {
                foreach (Auto car in cars)
                {
                    sw.WriteLine(car.Model + "," + car.FuelCost + "," + car.TankOnFuel);
                }
            }
        }
    }
}


