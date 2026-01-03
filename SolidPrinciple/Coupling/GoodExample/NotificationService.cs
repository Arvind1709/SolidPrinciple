using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple.Coupling.GoodExample
{
    internal class NotificationService
    {
        private readonly IMessageService _messageService;

        public NotificationService(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Notify(string message)
        {
            _messageService.Send(message);
        }


        //✔ Replace behavior easily
        //✔ Easy unit testing
        //✔ Follows DIP
        //✔ Loose coupling achieved

        //IMessageService service = new EmailService();
        //var notification = new NotificationService(service);
        //notification.Notify("Hello");
    }
}
