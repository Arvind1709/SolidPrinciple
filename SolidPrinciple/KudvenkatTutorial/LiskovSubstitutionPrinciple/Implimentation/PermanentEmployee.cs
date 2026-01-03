using SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation
{
    internal class PermanentEmployee :Employee
    {
        public PermanentEmployee()
        {
        }
        public PermanentEmployee(int id, string name) : base(id, name)
        {
        }
        public override decimal CalculateBonus(decimal salary)
        {
            return salary * 0.10M;
        }
        public override decimal GetMinimumSalary()
        {
            return 15000;
        }
    }
}
