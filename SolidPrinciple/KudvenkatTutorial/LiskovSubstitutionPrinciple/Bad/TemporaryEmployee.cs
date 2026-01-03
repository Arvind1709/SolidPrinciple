using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Bad
{
    internal class TemporaryEmployee : Employee
    {
        public TemporaryEmployee()
        {
        }
        public TemporaryEmployee(int id, string name) : base(id, name)
        {
        }
        public override double CalculateBonus(double salary)
        {
            throw new NotImplementedException();
        }
    
    }
}
