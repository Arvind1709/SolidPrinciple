using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Bad
{
    internal abstract class Employee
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
        public abstract double CalculateBonus(double salary);
        
        public override string ToString()
        {
            return string.Format("Id: {0}, Name: {1}", Id, Name);
        }
    }
}
