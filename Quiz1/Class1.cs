using System;

namespace Quiz1
{
    // Task 4: Account class
    public class Account
    {
        public string account_number;

        public Account(string accNum)
        {
            account_number = accNum;
        }
    }

    public class Program
    {
        // Task 1: Method to get circle diameter
        public static double getCircleDiameter(double radius)
        {
            return radius * 2;
        }

        // Task 2: Struct Product
        public struct Product
        {
            public string code;
            public string description;
            public double price;

            public Product(string c, string d, double p)
            {
                code = c;
                description = d;
                price = p;
            }
        }

        // Task 3: Person class
        public class Person
        {
            public string full_name;

            // Constructor without parameter
            public Person()
            {
                full_name = "Default Name";
            }
        }

        public static void Main(string[] args)
        {
            // Example usage of getCircleDiameter
            double radius = 5.0;
            Console.WriteLine("Diameter: " + getCircleDiameter(radius));

            // Example usage of Product struct
            Product prod = new Product("P001", "Sample Product", 99.99);
            Console.WriteLine($"Code: {prod.code}, Description: {prod.description}, Price: {prod.price}");

            // Example usage of Person class
            Person person = new Person();
            Console.WriteLine("Full Name: " + person.full_name);

            // Example usage of Account class
            Account acc = new Account("ACC12345");
            Console.WriteLine("Account Number: " + acc.account_number);
        }
    }
}


