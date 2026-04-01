using System;
using System.Collections.Generic;
using System.Text;

namespace Kontrolltöö2
{



    public class Auto
    {
        public string Model { get; set; }
        public double FuelCost { get; set; }
        public double TankOnFuel { get; set; }

        public Auto(string model, double fuelCost, double tankOnFuel)
        {
            Model = model;
            FuelCost = fuelCost;
            TankOnFuel = tankOnFuel;
        }

        public double CalculateRange()
        {
            return (TankOnFuel / FuelCost) * 100;
        }
    }
}

