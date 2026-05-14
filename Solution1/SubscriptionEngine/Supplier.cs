// <copyright file="Supplier.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Represents supplier.
    /// </summary>
    public class Supplier : User
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Supplier"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="dob">The dob.</param>
        /// <param name="email">The email.</param>
        /// <param name="address">The address.</param>
        /// <param name="paymentInfo">The payment info.</param>
        public Supplier(string name, DateTime dob, string email, string address, string paymentInfo)
            : base(name, dob, email, address, paymentInfo)
        {
        }

        /// <summary>
        /// Gets the user role.
        /// </summary>
        public override UserRole Role => UserRole.Supplier;
    }
}
