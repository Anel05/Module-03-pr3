using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr3.Notifications
{
    public class SmsNotification : INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"SMS: {message}");
        }
    }
}
