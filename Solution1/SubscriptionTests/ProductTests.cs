using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using SubscriptionEngine;
using SubscriptionEngine.Authentication;
using SubscriptionEngine.Products;
using SubscriptionEngine.Repositories;

namespace SubscriptionTests
{
    public class ProductTests
    {
        private InMemoryProductRepository productRepository;

        private InMemoryActivityLogRepository activityLogRepository;

        private ProductHandler productHandler;

        [SetUp]
        public void Setup()
        {
            productRepository = new InMemoryProductRepository();
            activityLogRepository = new InMemoryActivityLogRepository();
            productHandler = new ProductHandler(productRepository, activityLogRepository);
        }

        [Test]
        public void NormalCaseAddProduct()
        {
            Supplier supplier = CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.SupplierGuid = supplier.ID;
            CoffeeProduct coffee = productHandler.AddCoffee(supplier, addCoffeeRequest);
            Assert.That(coffee.Name, Is.EqualTo("Ethiopian Yirgacheffe"));
            Assert.That(coffee.SupplierGuid, Is.EqualTo(supplier.ID));
            Assert.That(productRepository.GetAll(), Has.Count.EqualTo(1));
            Assert.That(productRepository.GetAll()[0].Name, Is.EqualTo("Ethiopian Yirgacheffe"));
        }

        [Test]
        public void NormalCaseActivityLogEntry()
        {
            Supplier supplier = CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.SupplierGuid = supplier.ID;
            CoffeeProduct coffee = productHandler.AddCoffee(supplier, addCoffeeRequest);
            List<ActivityLogEntry> logs = activityLogRepository.GetAll();
            Assert.That(logs, Has.Count.EqualTo(1));
            Assert.That(logs[0].Activity, Is.EqualTo("Add Coffee Product"));
            Assert.That(logs[0].UserEmail, Is.EqualTo(supplier.Email));
        }

        [Test]
        public void ExceptionalCaseMissingName()
        {
            Supplier supplier = CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.Name = string.Empty;
            Assert.Throws<Exception>(() => productHandler.AddCoffee(supplier, addCoffeeRequest));
        }

        [Test]
        public void ExceptionalCaseMissingBagSize()
        {
            Supplier supplier = CreateSupplier();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            addCoffeeRequest.BagSize.Clear();
            Assert.Throws<Exception>(() => productHandler.AddCoffee(supplier, addCoffeeRequest));
        }

        [Test]
        public void ExceptionalCaseCustomerAddsProduct()
        {
            Customer customer = CreateCustomer();
            AddCoffee addCoffeeRequest = this.CreateCoffeeRequest();
            Assert.Throws<Exception>(() => productHandler.AddCoffee(customer, addCoffeeRequest));
        }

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

        private Supplier CreateSupplier()
        {
            return new Supplier(
                Guid.NewGuid(),
                "Supplier",
                new DateTime(2000, 1, 1),
                "test@gmail.com",
                "111 address",
                "1234567890");
        }

        private Customer CreateCustomer()
        {
            return new Customer(
                Guid.NewGuid(),
                "Customer",
                new DateTime(2000, 1, 1),
                "test2@gmail.com",
                "111 address",
                "1234567890");
        }
    }
}
