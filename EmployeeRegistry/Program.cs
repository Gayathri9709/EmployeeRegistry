
using System;
using System.Collections.Generic;

// This class represents one employee
class Employee
{
    public string Name;
    public decimal Salary;

    // Constructor to create an employee
    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }

    // Method to display employee information
    public void DisplayInfo()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Salary: " + Salary + " SEK");
    }
}

// This class manages all employees
class EmployeeRegistry
{
    // List to store employees
    private List<Employee> employees = new List<Employee>();

    // Method to add an employee
    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
        Console.WriteLine("Employee added successfully!");
    }

    // Method to display all employees
    public void DisplayAllEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees registered yet.");
        }
        else
        {
            Console.WriteLine("\n--- Employee List ---");

            foreach (Employee employee in employees)
            {
                employee.DisplayInfo();
                Console.WriteLine("--------------------");
            }
        }
    }
}

// Main class where the program starts
class Program
{
    static void Main(string[] args)
    {
        EmployeeRegistry registry = new EmployeeRegistry();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== EMPLOYEE REGISTRY =====");
            Console.WriteLine("1. Add employee");
            Console.WriteLine("2. Show all employees");
            Console.WriteLine("3. Exit");

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.Write("Enter employee name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Enter employee salary: ");

                decimal salary;

                if (decimal.TryParse(Console.ReadLine(), out salary))
                {
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Name cannot be empty.");
                    }
                    else if (salary < 0)
                    {
                        Console.WriteLine("Salary cannot be negative.");
                    }
                    else
                    {
                        Employee employee = new Employee(name, salary);
                        registry.AddEmployee(employee);
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid salary.");
                }
            }
            else if (choice == "2")
            {
                registry.DisplayAllEmployees();
            }
            else if (choice == "3")
            {
                running = false;
                Console.WriteLine("Thank you for using Employee Registry!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
}

