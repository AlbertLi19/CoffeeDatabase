using SubscriptionEngine.Subscriptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine
{
    public class Subscription
    {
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

        public Guid ID { get; }

        public Guid CustomerID { get; }

        public CoffeeSelectionStrategy SelectionStrategy { get; private set; }

        public int BagSize {  get; private set; }

        public DeliveryFrequency DeliveryFrequency { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime StartDate { get; private set; }

        public string GetDetails => $"Customer ID: {CustomerID}, Selection Strategy: {SelectionStrategy}, Bag Size: {BagSize}oz, Delivery Frequency: {DeliveryFrequency}, Is Active: {IsActive}, Start Date: {StartDate.ToShortDateString()}";

        public void ChangeSelectionStrategy(CoffeeSelectionStrategy newStrategy)
        {
            this.SelectionStrategy = newStrategy;
        }

        public void ChangeBagSize(int newBagSize)
        {
            this.BagSize = newBagSize;
        }

        public void ChangeDeliveryFrequency(DeliveryFrequency newFrequency)
        {
            this.DeliveryFrequency = newFrequency;
        }

        public void PauseSubscription()
        {
            this.IsActive = false;
        }

        public void ResumeSubscription()
        {
            this.IsActive = true;
        }
    }
}
