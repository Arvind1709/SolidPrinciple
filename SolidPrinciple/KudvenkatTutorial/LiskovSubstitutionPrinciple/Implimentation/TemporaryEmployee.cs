using SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation
{
    internal class TemporaryEmployee : Employee
    {
        public TemporaryEmployee()
        {
        }
        public TemporaryEmployee(string name, int id) : base(id,name)
        {
        }
        public override decimal CalculateBonus(decimal salary)
        {
            return salary * 0.05M;
        }

        public override decimal GetMinimumSalary()
        {
            return 8000;
        }
    }
}
