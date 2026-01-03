using SolidPrinciple.KudvenkatTutorial.OpenClosePrinciple.Bad;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SolidPrinciple.KudvenkatTutorial.OpenClosePrinciple.Bad
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string EmployeeType { get; set; }
        public Employee()
        {

        }
        public Employee(int id, string name, string employeeType)
        {
            Id = id;
            Name = name;
            EmployeeType = employeeType;
        }
        public double CalculateBonus(double salary)
        {
            if (EmployeeType == "Permanent") // Permanent Employee
            {
                return salary * 0.10;
            }
            else if (EmployeeType == "Contract") // Contract Employee
            {
                return salary * 0.05;
            }
            else
            {
                throw new Exception("Invalid Employee Type");
            }
        }
        public override string ToString()
        {
            return string.Format("Id: {0}, Name: {1}, EmployeeType: {2}", Id, Name, EmployeeType);
        }

        //Sure — let’s break it down **slowly, line by line**, and then I’ll show **modern C# alternatives** and **why this method exists at all**.

        //---
        //
        //## 1️⃣ What is `ToString()`?
        //
        //In C#, **every class ultimately inherits from `object`**.
        //
        //`object` has a virtual method:
        //
        //```csharp
        //public virtual string ToString();
        //```
        //
        //👉 Its default behavior returns the** class name**, which is usually not useful.
        //
        //So we **override** it to provide a** meaningful string representation** of an object.
        //
        //---
        //
        //## 2️⃣ Your code explained line by line
        //
        //```csharp
        //public override string ToString()
        //        {
        //            return string.Format(
        //                "Id: {0}, Name: {1}, EmployeeType: {2}",
        //                Id, Name, EmployeeType
        //            );
        //        }
        //```
        //
        //### `public override`
        //
        //* `override` → you are **replacing** the base `object.ToString()` implementation
        //* `public` → must match the base method’s access level
        //
        //---

        //### `string.Format(...)`
        //
        //This builds a formatted string using ** placeholders**.
        //
        //#### Format string
        //
        //```csharp
        //"Id: {0}, Name: {1}, EmployeeType: {2}"
        //```
        //
        //* `{0}` → replaced by `Id`
        //* `{1}` → replaced by `Name`
        //* `{2}` → replaced by `EmployeeType`
        //
        //#### Arguments
        //
        //```csharp
        //Id, Name, EmployeeType
        //```
        //
        //They are substituted **in order**.
        //
        //---
        //
        //## 3️⃣ What happens at runtime
        //
        //If an object has:
        //
        //```csharp
        //Id = 101
        //Name = "Arvind"
        //EmployeeType = "Permanent"
        //```
        //
        //Calling:
        //
        //```csharp
        //Console.WriteLine(employee.ToString());
        //```
        //
        //Output:
        //
        //```
        //Id: 101, Name: Arvind, EmployeeType: Permanent
        //```
        //
        //✔ Human - readable
        //✔ Debug - friendly
        //✔ Logging - friendly
        //
        //-- -
        //
        //## 4️⃣ Why overriding `ToString()` is useful
        //
        //You get meaningful output when:
        //
        //*Logging objects
        //* Debugging
        //* Printing collections
        //* Writing diagnostics
        //
        //Example:
        //
        //```csharp
        //Console.WriteLine(employee);
        //```
        //
        //This automatically calls `ToString()`.
        //
        //---
        //
        //## 5️⃣ Modern C# alternative (recommended)
        //
        //### String interpolation (cleaner)
        //
        //```csharp
        //public override string ToString()
        //{
        //    return $"Id: {Id}, Name: {Name}, EmployeeType: {EmployeeType}";
        //}
        //```
        //
        //✔ More readable
        //✔ Compile-time safety
        //✔ Preferred in modern C#
        //
        //---
        //
        //## 6️⃣ Interview tip (important)
        //
        //If asked *“Why override ToString()?”*:
        //
        //> *To provide a meaningful string representation of an object for logging, debugging, and display purposes instead of the default class name.*
        //
        //---
        //
        //## 7️⃣ Common mistakes to avoid
        //
        //❌ Forgetting `override`
        //❌ Doing heavy logic inside `ToString()`
        //❌ Throwing exceptions in `ToString()`
        //
        //---
        //
        //## 8️⃣ One-line summary
        //
        //> **This method customizes how an object is represented as a string, replacing the default behavior of `object.ToString()`.**
        //
        //---
        //
        //If you want, next I can:
        //
        //*Compare `string.Format` vs interpolation
        //* Explain `{0}`, `{ 1}` formatting in depth
        //* Show `ToString()` best practices for entities
        //
        //Just tell me 👍

    }
}
