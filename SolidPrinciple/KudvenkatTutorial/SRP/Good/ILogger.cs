using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.KudvenkatTutorial.SRP.Good
{
    internal interface ILogger
    {
        void LogError(string message);
    }
}
