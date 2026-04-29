using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class SystemAdministrator : User
    {
        public SystemAdministrator(string name, DateTime dob, string email, string address, string paymentInfo) : base(name, dob, email, address, paymentInfo)
        {
        }

        public override UserRole Role => UserRole.SystemAdministrator;
    }
}
