// <copyright file="ProductTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SubscriptionTests
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using NUnit.Framework;
    using SubscriptionEngine;
    using SubscriptionEngine.Authentication;
    using SubscriptionEngine.Products;
    using SubscriptionEngine.Repositories;

    /// <summary>
    /// Represents product tests.
    /// </summary>
    public class ProductTests
    {
        /// <summary>
        /// Stores the product repository.
        /// </summary>
        private InMemoryProductRepository productRepository;

        /// <summary>
        /// Stores the activity log repository.
        /// </summary>
        private InMemoryActivityLogRepository activityLogRepository;

        /// <summary>
        /// Stores the product handler.
        /// </summary>
        private ProductHandler productHandler;

        /// <summary>
        /// Executes the setup operation.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            this.productRepository = new InMemoryProductRepository();
            this.activityLogRepository = new InMemoryActivityLogRepository();
            this.productHandler = new ProductHandler(this.productRepository, this.activityLogRepository);
        }

        /// <summary>
        /// Executes the normal case add product operation.
        /// </summary>
        [Test]
        public void NormalCaseAddProduct()
        {
            Supplier supplier = this.CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.SupplierGuid = supplier.ID;
            CoffeeProduct coffee = this.productHandler.AddCoffee(supplier, addCoffeeRequest);
            Assert.That(coffee.Name, Is.EqualTo("Ethiopian Yirgacheffe"));
            Assert.That(coffee.SupplierGuid, Is.EqualTo(supplier.ID));
            Assert.That(this.productRepository.GetAll(), Has.Count.EqualTo(1));
            Assert.That(this.productRepository.GetAll()[0].Name, Is.EqualTo("Ethiopian Yirgacheffe"));
        }

        /// <summary>
        /// Executes the normal case activity log entry operation.
        /// </summary>
        [Test]
        public void NormalCaseActivityLogEntry()
        {
            Supplier supplier = this.CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.SupplierGuid = supplier.ID;
            CoffeeProduct coffee = this.productHandler.AddCoffee(supplier, addCoffeeRequest);
            List<ActivityLogEntry> logs = this.activityLogRepository.GetAll();
            Assert.That(logs, Has.Count.EqualTo(1));
            Assert.That(logs[0].Activity, Is.EqualTo("Add Coffee Product"));
            Assert.That(logs[0].UserEmail, Is.EqualTo(supplier.Email));
        }

        /// <summary>
        /// Executes the exceptional case missing name operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseMissingName()
        {
            Supplier supplier = this.CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.Name = string.Empty;
            Assert.Throws<Exception>(() => this.productHandler.AddCoffee(supplier, addCoffeeRequest));
        }

        /// <summary>
        /// Executes the exceptional case missing bag size operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseMissingBagSize()
        {
            Supplier supplier = this.CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.BagSize.Clear();
            Assert.Throws<Exception>(() => this.productHandler.AddCoffee(supplier, addCoffeeRequest));
        }

        /// <summary>
        /// Executes the exceptional case customer adds product operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseCustomerAddsProduct()
        {
            Customer customer = this.CreateCustomer();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            Assert.Throws<Exception>(() => this.productHandler.AddCoffee(customer, addCoffeeRequest));
        }

        /// <summary>
        /// Executes the create coffee request operation.
        /// </summary>
        /// <returns>The result of the create coffee request operation.</returns>
        private AddCoffee CreateCoffeeRequest()
        {
            return new AddCoffee
            {
                Name = "Ethiopian Yirgacheffe",
                Origin = "Ethiopia",
                Roast = RoastType.Light,
                FlavorNotes = new List<string> { "Floral", "Citrus", "Tea-like" },
                BagSize = new List<int> { 12, 48 },
                PricePerSize = 15.99,
            };
        }

        /// <summary>
        /// Executes the create supplier operation.
        /// </summary>
        /// <returns>The result of the create supplier operation.</returns>
        private Supplier CreateSupplier()
        {
            return new Supplier(
                "Supplier",
                new DateTime(2000, 1, 1),
                "test@gmail.com",
                "111 address",
                "1234567890");
        }

        /// <summary>
        /// Executes the create customer operation.
        /// </summary>
        /// <returns>The result of the create customer operation.</returns>
        private Customer CreateCustomer()
        {
            return new Customer(
                "Customer",
                new DateTime(2000, 1, 1),
                "test2@gmail.com",
                "111 address",
                "1234567890");
        }
    }
}
