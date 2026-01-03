using SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation
{
    internal class ContractEmployee : IEmployee
    {
        int Id;
        string Name;
        int IEmployee.Id { get => Id; set => Id = value; }
        string IEmployee.Name { get => Name; set => Name = value; }

        public ContractEmployee()
        {
        }
        public ContractEmployee(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public decimal GetMinimumSalary()
        {
            return 5000;
        }
    }
}
