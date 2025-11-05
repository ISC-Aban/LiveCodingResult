using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public abstract class Vehicle : IVehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public float rentalRatePerDay { get; set; }
        public int Days { get; set; }
        public Vehicle()
        {

        }

        public abstract double calculateRentalCost(int days);
        public abstract string getDescription();

    }

    public class Car : Vehicle
    {
        public int Seats { get; set; }

        public Car(string brand, string model, float rentalRatePerDay, int days, int seats)
        {
            Brand = brand;
            Model = model;
            this.rentalRatePerDay = rentalRatePerDay;
            Days = days;
            Seats = seats;
        }
        public override double calculateRentalCost(int days) => rentalRatePerDay * days;
        public override string getDescription()
        {
            string result = $"{Brand} {Model} (Car) - Total cost: {calculateRentalCost(Days)}";
            return result;
        }
    }

    public class Truck : Vehicle
    {   
        //Tons
        public int cargoWeight { get; set; }
        public Truck(string brand, string model, float rentalRatePerDay, int days, int cargoWeight) 
        {
            Brand = brand;
            Model = model;
            this.rentalRatePerDay = rentalRatePerDay;
            this.cargoWeight = cargoWeight;
            Days = days;
        }
        public override double calculateRentalCost(int days) => (rentalRatePerDay * days) + (cargoWeight * 50);
        public override string getDescription()
        {
            string result = $"{Brand} {Model} (Truck) - Total cost: {calculateRentalCost(Days)}";
            return result;
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool helmetIncluded { get; set; }
        public Motorcycle(string brand, string model, float rentalRatePerDay, int days, bool helmetIncluded) 
        {
            Brand = brand;
            Model = model;
            this.rentalRatePerDay = rentalRatePerDay;
            this.helmetIncluded = helmetIncluded;
            Days = days;
        }
        public override double calculateRentalCost(int days) => (helmetIncluded) ? (rentalRatePerDay * days) + 10 : rentalRatePerDay * days;
        public override string getDescription() {
            string result = $"{Brand} {Model} (Motorcycle) - Total cost: {calculateRentalCost(Days)}";
            return result;
        } 

    }

    public interface IVehicle
    {
        double calculateRentalCost(int days);
        string getDescription();
    }

}
