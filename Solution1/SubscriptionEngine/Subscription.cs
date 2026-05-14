// <copyright file="Subscription.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionEngine
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using SubscriptionEngine.Subscriptions;

    /// <summary>
    /// Represents subscription.
    /// </summary>
    public class Subscription
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Subscription"/> class.
        /// </summary>
        /// <param name="customerID">The customer id.</param>
        /// <param name="selectionStrategy">The selection strategy.</param>
        /// <param name="bagSize">The bag size.</param>
        /// <param name="deliveryFrequency">The delivery frequency.</param>
        /// <param name="startDate">The start date.</param>
        public Subscription(Guid customerID, CoffeeSelectionStrategy selectionStrategy, int bagSize, DeliveryFrequency deliveryFrequency, DateTime startDate)
        {
            this.ID = Guid.NewGuid();
            this.CustomerID = customerID;
            this.SelectionStrategy = selectionStrategy;
            this.BagSize = bagSize;
            this.DeliveryFrequency = deliveryFrequency;
            this.IsActive = true;
            this.StartDate = startDate;
        }

        /// <summary>
        /// Gets the id.
        /// </summary>
        public Guid ID { get; }

        /// <summary>
        /// Gets the customer id.
        /// </summary>
        public Guid CustomerID { get; }

        /// <summary>
        /// Gets the selection strategy.
        /// </summary>
        public CoffeeSelectionStrategy SelectionStrategy { get; private set; }

        /// <summary>
        /// Gets the bag size.
        /// </summary>
        public int BagSize { get; private set; }

        /// <summary>
        /// Gets the delivery frequency.
        /// </summary>
        public DeliveryFrequency DeliveryFrequency { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the subscription is active.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Gets the start date.
        /// </summary>
        public DateTime StartDate { get; private set; }

        /// <summary>
        /// Gets the subscription details.
        /// </summary>
        public string GetDetails => $"Customer ID: {this.CustomerID}, Selection Strategy: {this.SelectionStrategy}, Bag Size: {this.BagSize}oz, Delivery Frequency: {this.DeliveryFrequency}, Is Active: {this.IsActive}, Start Date: {this.StartDate.ToShortDateString()}";

        /// <summary>
        /// Executes the change selection strategy operation.
        /// </summary>
        /// <param name="newStrategy">The new strategy.</param>
        public void ChangeSelectionStrategy(CoffeeSelectionStrategy newStrategy)
        {
            this.SelectionStrategy = newStrategy;
        }

        /// <summary>
        /// Executes the change bag size operation.
        /// </summary>
        /// <param name="newBagSize">The new bag size.</param>
        public void ChangeBagSize(int newBagSize)
        {
            this.BagSize = newBagSize;
        }

        /// <summary>
        /// Executes the change delivery frequency operation.
        /// </summary>
        /// <param name="newFrequency">The new frequency.</param>
        public void ChangeDeliveryFrequency(DeliveryFrequency newFrequency)
        {
            this.DeliveryFrequency = newFrequency;
        }

        /// <summary>
        /// Executes the pause subscription operation.
        /// </summary>
        public void PauseSubscription()
        {
            this.IsActive = false;
        }

        /// <summary>
        /// Executes the resume subscription operation.
        /// </summary>
        public void ResumeSubscription()
        {
            this.IsActive = true;
        }
    }
}
