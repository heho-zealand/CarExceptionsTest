using System;

namespace CarExceptionsTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Test af class Car!");
            Car car1 = new Car();
            car1.Brand = "BMW";
            car1.Model = "M3";
            car1.RegNo = "AB12345";
            car1.HorsePower = 500;
            car1.Doors = 2;

            Console.WriteLine(car1.Brand);
            Console.WriteLine(car1.Model);
            Console.WriteLine(car1.RegNo);
            Console.WriteLine(car1.HorsePower);
            Console.WriteLine(car1.Doors);

            try // Brand er null
            {
                car1.Brand = null;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            try // Brand er tom
            {
                car1.Brand = "";
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            try // Model skal have en værdi
            {
                car1.Model = "";
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            try // Model må max indeholde 20 karakterer
            {
                car1.Model = "123456789012345678901";
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            try // RegNo er forkert format
            {
                car1.RegNo = "ABC 1234";
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }


            Console.WriteLine();
            Console.WriteLine("Test af class CarValid!");

            CarValidate car = new CarValidate("BMW", "M3", "AB12345", 500, 2);
            car.Validate(); // Ingen exception

            car = new CarValidate("", "M3", "AB12345", 500, 2); //Brand er tom
            try
            {
                car.Validate();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            car = new CarValidate(null, "M3", "AB12345", 500, 2); //Brand er null
            try
            {
                car.Validate();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            car = new CarValidate("BMW", "", "AB12345", 500, 2); //Model er tom
            try
            {
                car.Validate();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            car = new CarValidate("BMW", "123456789012345678901", "AB12345", 500, 2);
            try
            {
                car.Validate();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }

            car = new CarValidate("BMW", "M3", "ABC 1234", 500, 2); //RegNo er forkert format 
            try
            {
                car.Validate();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }


           
        }
    }
}
