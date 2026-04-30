// <copyright file="User.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents user.
    /// </summary>
    public abstract class User
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="User"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="dob">The dob.</param>
        /// <param name="email">The email.</param>
        /// <param name="address">The address.</param>
        /// <param name="paymentInfo">The payment info.</param>
        protected User(string name, DateTime dob, string email, string address, string paymentInfo)
        {
            this.ID = Guid.NewGuid();
            this.Name = name;
            this.Dob = dob;
            this.Email = email;
            this.Address = address;
            this.PaymentInfo = paymentInfo;
        }

        /// <summary>
        /// Gets the id.
        /// </summary>
        public Guid ID { get; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the dob.
        /// </summary>
        public DateTime Dob { get; }

        /// <summary>
        /// Gets the email.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Gets the address.
        /// </summary>
        public string Address { get; }

        /// <summary>
        /// Gets the payment info.
        /// </summary>
        public string PaymentInfo { get; }

        /// <summary>
        /// Gets the role.
        /// </summary>
        public abstract UserRole Role { get; }
    }
}
