using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good
{
    internal interface IEmployeeBonus
    {
        decimal CalculateBonus(decimal salary);
    }
}
