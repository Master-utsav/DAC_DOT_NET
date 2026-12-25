using System.Runtime.Intrinsics.X86;

namespace assignment1
{
    internal class Program
    {
        //Create a Class Employee with the following specifications

        //Properties
        //----------
        //string Name -> no blank names should be allowed
        //int EmpNo -> must be greater than 0
        //decimal Basic -> must be between some range
        //short DeptNo -> must be > 0

        //Methods
        //-------
        //decimal GetNetSalary() -> returns calculated net salary(Use any formula to get net salary based on Basic salary)
        static void Main(string[] args)
        {
            Employee employee = new()
            {
                Name = "Utsav",
                EmpNo = 1,
                Basic = 4000,
                DeptNo = 2
            };

            Console.WriteLine(employee);
        }
    }

    public class Employee
    {
        public String Name;
        public int EmpNo;
        public decimal Basic;
        public short DeptNo;

        public decimal GetNetSalary()
        {
            return Basic * (decimal)1.5;
        }

        public override string ToString()
        { 
            return $" Name: {Name}\n EmpNo: {EmpNo}\n Basic: {Basic}\n DeptNo: {DeptNo}\n GetNetSalary: {GetNetSalary()}";
        }
    }
}
