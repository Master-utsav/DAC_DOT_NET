using Microsoft.VisualBasic;
using System.Net.NetworkInformation;
using System.Runtime.ConstrainedExecution;
using static System.Net.Mime.MediaTypeNames;

namespace assignment2_inheritance_q1
{
    //Assignment 1: Vehicle Management System – Inheritance

    //Problem Statement:

    //Develop a vehicle management application.

    //Requirements:

    //1. Create a base class Vehicle with the following properties:
    //- RegistrationNumber
    //- Brand
    //- Model
    //- Speed
    //2. Add the following methods to the base class:
    //- Start() – Display a message that the vehicle has started.
    //- Stop() – Display a message that the vehicle has stopped.
    //- DisplayDetails() – Display vehicle information.
    //3. Create two derived classes:
    //- Car
    //- Bike
    //4. In the Car class:
    //- Add a property NumberOfDoors.
    //- Override DisplayDetails() to display car-specific information.
    //5. In the Bike class:
    //- Add a property BikeType (Sports, Cruiser, etc.).
    //- Override DisplayDetails() to display bike-specific information.
    //6. Create constructors in all three classes and demonstrate constructor chaining using base().

    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle v1 = new Car()
            {
                Model = "Class-B",
                Brand = "Mercedez",
                NumberOfDoors = 4,
                Speed = 75.5
            };
            v1.DisplayDetails();
            Console.WriteLine("------------------------------");
            Vehicle v2 = new Bike()
            {
                BikeType = "mountain-bike",
                Speed = 120
            };
            v2.DisplayDetails();

        }
    }

    public class Vehicle
    {
        protected static int counter;
        protected string prefix = "REG_NUMBER_";
        protected String RegistrationNumber;
        public String Brand;
        public String Model;
        public double Speed;

        public Vehicle(string Brand = "General_Vehicle", String Model = "General_Class", double Speed = 60.0)
        { 
            RegistrationNumber = prefix + (++counter).ToString();
            this.Brand = Brand;
            this.Model = Model;
            this.Speed = Speed;
        }

        public void Start()
        {
            Console.WriteLine("Display a message that the vehicle has started.");

        }
        public void Stop()
        {
            Console.WriteLine("Display a message that the vehicle has stopped.");

        }

        virtual public void DisplayDetails()
        {
            Console.WriteLine(this.ToString());
        }

        public override string ToString()
        {
            return $" RegistrationNumber: {RegistrationNumber}\n Brand: {Brand}\n Model: {Model}\n Speed: {Speed}";
        }

    }

    public class Car : Vehicle
    {
        public int NumberOfDoors;
        private string suffix = "_CAR";

        public Car(string Brand="Mercedes", String Model="Class-C", double Speed=60.0, int NumberOfDoors=4) : base(Brand, Model, Speed)
        {
            RegistrationNumber = RegistrationNumber + suffix;
            this.Brand = Brand;
            this.Model = Model;
            this.Speed = Speed;
            this.NumberOfDoors = NumberOfDoors;
        }
        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($" NumberOfDoors: {NumberOfDoors}");
        }

    }

    public class Bike : Vehicle
    {
        public string BikeType;
        private string suffix = "_BIKE";
        public Bike(string Brand = "TVS", String Model = "abcx", double Speed = 60.0, String BikeType = "R15") : base(Brand, Model, Speed)
        {
            RegistrationNumber = RegistrationNumber + suffix;
            this.Brand = Brand;
            this.Model = Model;
            this.Speed = Speed;
            this.BikeType = BikeType;
        }
        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($" BikeType: {BikeType}");
        }
    }

}
