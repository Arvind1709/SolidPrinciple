// See https://aka.ms/new-console-template for more information

using SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Abstract;

Console.WriteLine("===Start of programe===");

List<Employee> employees = new List<Employee>();
employees.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.PermanentEmployee(1, "Mark"));
employees.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.TemporaryEmployee("John", 2));
//employees.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.ContractEmployee(3, "Pam"));

foreach (var emp in employees)
{
    Console.WriteLine($"Employee Name: {emp.Name}, Minimum Salary: {emp.GetMinimumSalary()}, Bonus on 20000: {emp.CalculateBonus(20000)}");
}

List<SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good.IEmployee> employees2 = new List<SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Good.IEmployee>();
employees2.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.PermanentEmployee(1, "Mark"));
employees2.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.TemporaryEmployee("John", 2));
employees2.Add(new SolidPrinciple.KudvenkatTutorial.LiskovSubstitutionPrinciple.Implimentation.ContractEmployee(3, "Pam"));
foreach (var emp in employees2)
{
    Console.WriteLine($"Employee Name: {emp.Name}, Minimum Salary: {emp.GetMinimumSalary()}");
}




Console.ReadLine();
Console.WriteLine("===End of programe===");
Console.ReadLine();
