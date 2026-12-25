using System.Diagnostics.Contracts;
using System.Timers;

namespace assignment2_inheritance_q2
{
    //Assignment 2: Employee Payroll System – Hierarchical Inheritance

    //Problem Statement:

    //Develop an employee payroll application for an organisation.

    //Requirements:

    //1. Create an abstract base class Employee containing:
    //- EmployeeId
    //- EmployeeName
    //- BasicSalary
    //2. Create a abstract method CalculateSalary() in the base class.

    //3. Create three derived classes:
    //- PermanentEmployee
    //- ContractEmployee
    //- PartTimeEmployee
    //4. Implement salary calculations as follows:
    //Employee Type   Salary Calculation
    //Permanent Basic +20 % HRA + 10 % DA
    //Contract Basic +10 % HRA
    //Part-time Basic +HoursWorked × HourlyRate

    //5. Override CalculateSalary() in each derived class.

    //6. Create individual objects of all three classes and display their salary details.

    //7. Demonstrate runtime polymorphism by assigning derived-class objects to base-class references and invoking CalculateSalary().
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new PermanentEmployee("utsav-permanent", 4000, 2000, 1000);
            Employee emp2 = new ContractEmployee("utsav-contract", 4000, 2000);
            Employee emp3 = new PartTimeEmployee("utsav-part-time", 4000, 2, 1000);

            Console.WriteLine(emp1);
            Console.WriteLine(emp2);
            Console.WriteLine(emp3);
        }
    }

    abstract public class IEmployee
    {
        protected int EmployeeId;
        public String EmployeeName;
        public decimal BasicSalary;
        abstract public decimal CalculateSalary();
    }

    public class Employee : IEmployee
    {

        private static int counter;
        public Employee(String employeeName, decimal basicSalary)
        {
            EmployeeId = ++counter;
            EmployeeName = employeeName;
            BasicSalary = basicSalary;
        }
        public override decimal CalculateSalary()
        {
            return BasicSalary;
        }

        public override string ToString()
        {
            return $"ID: {EmployeeId}\nName: {EmployeeName}\nBasic Salary: {BasicSalary}\nNet-Salary: {CalculateSalary()}\n";
        }
    }

    //- PermanentEmployee
    public class PermanentEmployee : Employee
    {
        private decimal HRA;
        private decimal DA;
        public PermanentEmployee(String employeeName, decimal basicSalary, decimal hra, decimal da) : base(employeeName, basicSalary)
        {
            HRA = hra;
            DA = da;
        }
        public override decimal CalculateSalary()
        {
            return BasicSalary + (0.2m * HRA) + (0.1m * DA);
        }
    }


    //- ContractEmployee
    public class ContractEmployee : Employee
    {
        private decimal HRA;
        public ContractEmployee(String employeeName, decimal basicSalary, decimal hra) : base(employeeName, basicSalary)
        {
            HRA = hra;
        }
        public override decimal CalculateSalary()
        {
            return BasicSalary + (0.2m * HRA);
        }
    }


    //- PartTimeEmployee
    public class PartTimeEmployee : Employee
    {
        private int HoursWorked;
        private decimal HourlyRate;
        public PartTimeEmployee(String employeeName, decimal basicSalary, int hoursWorked, decimal hourlyRate) : base(employeeName, basicSalary)
        {
            HoursWorked = hoursWorked;
            HourlyRate = hourlyRate;
        }
        public override decimal CalculateSalary()
        {
            return BasicSalary + (HoursWorked * HourlyRate);
        }
    }

}
