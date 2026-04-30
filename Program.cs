using System;

namespace BankAccountSystem
{
    // Base Class
    class BankAccount
    {
        // Private fields (Encapsulation)
        private string accountNumber;
        private double balance;

        // Constructor
        public BankAccount(string accountNumber, double balance)
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
        }

        // Public Getter
        public string GetAccountNumber()
        {
            return accountNumber;
        }

        public double GetBalance()
        {
            return balance;
        }

        // Protected method for child classes
        protected void SetBalance(double amount)
        {
            balance = amount;
        }

        // Deposit Method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine("Deposited: " + amount);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        // Virtual Withdraw Method
        public virtual void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdrawn: " + amount);
            }
            else
            {
                Console.WriteLine("Insufficient balance.");
            }
        }
    }

    // Derived Class: SavingsAccount
    class SavingsAccount : BankAccount
    {
        public SavingsAccount(string accNo, double balance)
            : base(accNo, balance)
        {
        }

        public override void Withdraw(double amount)
        {
            // Minimum balance must remain 500
            if (GetBalance() - amount >= 500)
            {
                SetBalance(GetBalance() - amount);
                Console.WriteLine("Savings Withdrawn: " + amount);
            }
            else
            {
                Console.WriteLine("Cannot withdraw. Minimum balance must remain 500.");
            }
        }
    }

    // Derived Class: CurrentAccount
    class CurrentAccount : BankAccount
    {
        public CurrentAccount(string accNo, double balance)
            : base(accNo, balance)
        {
        }

        public override void Withdraw(double amount)
        {
            // Allow overdraft up to -1000
            if (GetBalance() - amount >= -1000)
            {
                SetBalance(GetBalance() - amount);
                Console.WriteLine("Current Withdrawn: " + amount);
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Polymorphism
            BankAccount acc1 = new SavingsAccount("SA101", 2000);
            BankAccount acc2 = new CurrentAccount("CA202", 500);

            acc1.Withdraw(1200);
            Console.WriteLine("Savings Balance: " + acc1.GetBalance());

            acc2.Withdraw(1200);
            Console.WriteLine("Current Balance: " + acc2.GetBalance());
        }
    }
}



Console.WriteLine("==================================");

using System;
using System.Collections.Generic;

namespace OnlineShoppingCart
{
    // Base Class
    class Product
    {
        // Private fields (Encapsulation)
        private string name;
        private double price;
        private int quantity;

        // Constructor
        public Product(string name, double price, int quantity)
        {
            this.name = name;
            this.price = price;
            this.quantity = quantity;
        }

        // Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                    price = value;
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value >= 0)
                    quantity = value;
            }
        }

        // Virtual method
        public virtual double GetTotalPrice()
        {
            return price * quantity;
        }
    }

    // Derived Class: Digital Product
    class DigitalProduct : Product
    {
        public DigitalProduct(string name, double price, int quantity)
            : base(name, price, quantity)
        {
        }
    }

    // Derived Class: Physical Product
    class PhysicalProduct : Product
    {
        public PhysicalProduct(string name, double price, int quantity)
            : base(name, price, quantity)
        {
        }
    }

    // Shopping Cart Class
    class ShoppingCart
    {
        private List<Product> products = new List<Product>();

        // Add Product
        public void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine(product.Name + " added to cart.");
        }

        // Remove Product
        public void RemoveProduct(string productName)
        {
            Product found = null;

            foreach (Product product in products)
            {
                if (product.Name == productName)
                {
                    found = product;
                    break;
                }
            }

            if (found != null)
            {
                products.Remove(found);
                Console.WriteLine(productName + " removed from cart.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        // Calculate Total
        public double CalculateTotal()
        {
            double total = 0;

            foreach (Product product in products)
            {
                total += product.GetTotalPrice();
            }

            return total;
        }

        // Bonus: Apply Discount
        public double ApplyDiscount(double percent)
        {
            double total = CalculateTotal();
            return total - (total * percent / 100);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ShoppingCart cart = new ShoppingCart();

            Product p1 = new DigitalProduct("Windows License", 1000, 1);
            Product p2 = new PhysicalProduct("Laptop Mouse", 250, 2);

            cart.AddProduct(p1);
            cart.AddProduct(p2);

            Console.WriteLine("Total = " + cart.CalculateTotal());

            Console.WriteLine("After 10% Discount = " + cart.ApplyDiscount(10));

            cart.RemoveProduct("Laptop Mouse");

            Console.WriteLine("New Total = " + cart.CalculateTotal());
        }
    }
}
("======================================")
    using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem
{
    // Abstract Class
    abstract class Employee
    {
        // Properties
        public string Name { get; set; }
        public double Salary { get; set; }

        // Constructor
        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        // Abstract Method
        public abstract double CalculateBonus();

        // Bonus Method
        public virtual void DisplayEmployeeInfo()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Salary: " + Salary);
            Console.WriteLine("Bonus: " + CalculateBonus());
            Console.WriteLine("----------------------");
        }
    }

    // Derived Class: Manager
    class Manager : Employee
    {
        public Manager(string name, double salary)
            : base(name, salary)
        {
        }

        public override double CalculateBonus()
        {
            return Salary * 0.20; // 20%
        }
    }

    // Derived Class: Developer
    class Developer : Employee
    {
        public Developer(string name, double salary)
            : base(name, salary)
        {
        }

        public override double CalculateBonus()
        {
            return Salary * 0.10; // 10%
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Polymorphism
            List<Employee> employees = new List<Employee>();

            employees.Add(new Manager("Ahmed", 10000));
            employees.Add(new Developer("Youssef", 8000));
            employees.Add(new Manager("Sara", 12000));
            employees.Add(new Developer("Ali", 7000));

            foreach (Employee emp in employees)
            {
                emp.DisplayEmployeeInfo();
            }
        }
    }
}

(======================================================================)

    using System;
using System.Collections.Generic;

namespace VehicleRentalSystem
{
    // Base Class
    class Vehicle
    {
        // Properties
        public string Brand { get; set; }
        public string Model { get; set; }
        public double RentalPricePerDay { get; set; }

        // Constructor
        public Vehicle(string brand, string model, double rentalPricePerDay)
        {
            Brand = brand;
            Model = model;
            RentalPricePerDay = rentalPricePerDay;
        }

        // Virtual Method
        public virtual double CalculateRentalCost(int days)
        {
            return RentalPricePerDay * days;
        }

        // Bonus: Late Return Penalty
        public double AddLatePenalty(int lateDays)
        {
            return lateDays * 50; // 50 per late day
        }

        public virtual void DisplayInfo(int days, int lateDays)
        {
            double total = CalculateRentalCost(days) + AddLatePenalty(lateDays);

            Console.WriteLine("Vehicle: " + Brand + " " + Model);
            Console.WriteLine("Rental Cost: " + CalculateRentalCost(days));
            Console.WriteLine("Late Penalty: " + AddLatePenalty(lateDays));
            Console.WriteLine("Total Cost: " + total);
            Console.WriteLine("------------------------");
        }
    }

    // Derived Class: Car
    class Car : Vehicle
    {
        public Car(string brand, string model, double price)
            : base(brand, model, price)
        {
        }

        public override double CalculateRentalCost(int days)
        {
            return (RentalPricePerDay * days) + 100; // insurance fee
        }
    }

    // Derived Class: Bike
    class Bike : Vehicle
    {
        public Bike(string brand, string model, double price)
            : base(brand, model, price)
        {
        }

        public override double CalculateRentalCost(int days)
        {
            return RentalPricePerDay * days; // normal price
        }
    }

    // Derived Class: Truck
    class Truck : Vehicle
    {
        public Truck(string brand, string model, double price)
            : base(brand, model, price)
        {
        }

        public override double CalculateRentalCost(int days)
        {
            return (RentalPricePerDay * days) + 300; // loading fee
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Polymorphism
            List<Vehicle> vehicles = new List<Vehicle>();

            vehicles.Add(new Car("Toyota", "Corolla", 500));
            vehicles.Add(new Bike("Yamaha", "R15", 150));
            vehicles.Add(new Truck("Volvo", "FH16", 1000));

            int rentalDays = 3;
            int lateDays = 2;

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayInfo(rentalDays, lateDays);
            }
        }
    }
}
====================================\
using System;
using System.Collections.Generic;

namespace ELearningPlatform
{
    // Course Class (Encapsulation)
    class Course
    {
        private string courseName;
        private string courseCode;
        private List<string> enrolledStudents = new List<string>();

        public Course(string courseName, string courseCode)
        {
            this.courseName = courseName;
            this.courseCode = courseCode;
        }

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        public string CourseCode
        {
            get { return courseCode; }
            set { courseCode = value; }
        }

        // Bonus: Track students
        public void AddStudent(string studentName)
        {
            enrolledStudents.Add(studentName);
        }

        public void ShowStudents()
        {
            Console.WriteLine("Enrolled Students in " + courseName + ":");
            foreach (string student in enrolledStudents)
            {
                Console.WriteLine("- " + student);
            }
        }
    }

    // Abstract Class
    abstract class User
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public void Login()
        {
            Console.WriteLine(Name + " logged in.");
        }

        public void Logout()
        {
            Console.WriteLine(Name + " logged out.");
        }
    }

    // Derived Class: Student
    class Student : User
    {
        public Student(string name, string email)
            : base(name, email)
        {
        }

        public void EnrollInCourse(Course course)
        {
            course.AddStudent(Name);
            Console.WriteLine(Name + " enrolled in " + course.CourseName);
        }
    }

    // Derived Class: Instructor
    class Instructor : User
    {
        public Instructor(string name, string email)
            : base(name, email)
        {
        }

        public Course CreateCourse(string courseName, string courseCode)
        {
            Console.WriteLine(Name + " created course: " + courseName);
            return new Course(courseName, courseCode);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Instructor instructor = new Instructor("Ahmed", "ahmed@mail.com");
            Student student1 = new Student("Youssef", "youssef@mail.com");
            Student student2 = new Student("Sara", "sara@mail.com");

            instructor.Login();

            Course course1 = instructor.CreateCourse("C# Programming", "CS101");

            instructor.Logout();

            student1.Login();
            student1.EnrollInCourse(course1);
            student1.Logout();

            student2.Login();
            student2.EnrollInCourse(course1);
            student2.Logout();

            Console.WriteLine();
            course1.ShowStudents();
        }
    }
}
