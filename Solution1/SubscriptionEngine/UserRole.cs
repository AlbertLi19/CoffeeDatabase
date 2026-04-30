// <copyright file="UserRole.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Defines user role values.
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Represents the customer value.
        /// </summary>
        Customer,

        /// <summary>
        /// Represents the system administrator value.
        /// </summary>
        SystemAdministrator,

        /// <summary>
        /// Represents the subscription manager value.
        /// </summary>
        SubscriptionManager,

        /// <summary>
        /// Represents the supplier value.
        /// </summary>
        Supplier,
    }
}
