using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.Coupling.BadExample
{
    internal class NotificationService
    {
        private EmailService _emailService = new EmailService();

        public void Notify(string message)
        {
            _emailService.Send(message);
        }

        //Why this is tight coupling

        //NotificationService creates EmailService

        //Cannot replace Email with SMS / WhatsApp

        //Hard to test (no mocking)

        //Changes in EmailService affect NotificationService
    }
}
