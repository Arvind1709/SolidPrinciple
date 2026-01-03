using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.Coupling.GoodExample
{
    internal interface IMessageService
    {
        void Send(string message);
    }
}
