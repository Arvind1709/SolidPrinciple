using SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Abstract
{
    internal abstract class Employee : IEmployee, IEmployeeBonus
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Employee()
        {
        }

        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }


        public abstract decimal CalculateBonus(decimal salary);
        

        public abstract decimal GetMinimumSalary();
        



        //List<Employee> employees = new List<Employee>();
        //employees.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.PermanentEmployee(1, "Mark"));
        //employees.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.TemporaryEmployee("John", 2));
        ////employees.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.ContractEmployee(3, "Pam"));
        
        //foreach (var emp in employees)
        //{
        //    Console.WriteLine($"Employee Name: {emp.Name}, Minimum Salary: {emp.GetMinimumSalary()}, Bonus on 20000: {emp.CalculateBonus(20000)}");
        //}
        
        //List<SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good.IEmployee> employees2 = new List<SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good.IEmployee>();
        //employees2.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.PermanentEmployee(1, "Mark"));
        //employees2.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.TemporaryEmployee("John", 2));
        //employees2.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.ContractEmployee(3, "Pam"));
        //foreach (var emp in employees2)
        //{
        //    Console.WriteLine($"Employee Name: {emp.Name}, Minimum Salary: {emp.GetMinimumSalary()}");
        //}
    }
}
