

namespace SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Bad
{
    internal class ContractEmployee : Employee
    {
        public ContractEmployee()
        {
        }
        public ContractEmployee(int id, string name) : base(id, name)
        {
        }
        public override double CalculateBonus(double salary)
        {
            return salary * 0.05;
        }
    
    }
}
