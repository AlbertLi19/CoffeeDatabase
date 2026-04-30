using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    /// <summary>
    /// Represents system administrator.
    /// </summary>
    public class SystemAdministrator : User
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SystemAdministrator"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="dob">The dob.</param>
        /// <param name="email">The email.</param>
        /// <param name="address">The address.</param>
        /// <param name="paymentInfo">The payment info.</param>
        public SystemAdministrator(string name, DateTime dob, string email, string address, string paymentInfo) : base(name, dob, email, address, paymentInfo)
        {
        }

        /// <summary>
        /// Gets the user role.
        /// </summary>
        public override UserRole Role => UserRole.SystemAdministrator;
    }
}
