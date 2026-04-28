using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.AccountManagement
{
    public class RegistrationRequest
    {
        public string Name { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string ShippingAddress { get; set; } = string.Empty;

        public string PaymentInformation { get; set; } = string.Empty;

        public UserRole Role { get; set; }
    }
}
