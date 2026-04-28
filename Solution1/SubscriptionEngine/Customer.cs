using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class Customer : User
    {
        public Customer(Guid id, string name, DateTime dob, string email, string address, string paymentInfo) : base(id, name, dob, email, address, paymentInfo)
        {
        }

        public override UserRole Role => UserRole.Customer;
    }
}
