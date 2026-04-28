using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public abstract class User
    {
        protected User(Guid id, string name, DateTime dob, string email, string address, string paymentInfo)
        {
            ID = id;
            Name = name;
            Dob = dob;
            Email = email;
            Address = address;
            PaymentInfo = paymentInfo;
        }

        public Guid ID { get;}

        public string Name { get;}

        public DateTime Dob { get; }

        public string Email { get; }

        public string Address { get; }

        public string PaymentInfo { get; }

        public abstract UserRole Role { get; }

    }
}
