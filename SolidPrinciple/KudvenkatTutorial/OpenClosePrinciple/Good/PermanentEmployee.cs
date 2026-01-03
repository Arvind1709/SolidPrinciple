

namespace SolidPrinciple.KudvenkatTutorial.OpenClosePrinciple.Good
{
    internal class PermanentEmployee : Employee
    {
        public PermanentEmployee()
        {
        }
        public PermanentEmployee(int id, string name) : base(id, name)

        {
        }
        public override double CalculateBonus(double salary)
        {
            return salary * 0.10;
        }
    
    }
}
