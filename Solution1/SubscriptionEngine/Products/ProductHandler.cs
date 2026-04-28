using SubscriptionEngine.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Products
{
    public class ProductHandler
    {
        private IProductRepository productRepository;

        private IActivityLogRepository activityLogRepository;

        public ProductHandler(IProductRepository productRepository, IActivityLogRepository activityLogRepository)
        {
            this.productRepository = productRepository;
            this.activityLogRepository = activityLogRepository;
        }

        public CoffeeProduct AddCoffee(User user, AddCoffee coffeeRequest)
        {
            if (user == null)
            {
                throw new Exception("user cannot be null");
            }

            if (coffeeRequest == null)
            {
                throw new Exception("coffee cannot be null");
            }

            if (user.Role != UserRole.Supplier)
            {
                throw new Exception("only suppliers can add coffee products");
            }

            ValidateAddCoffee(coffeeRequest);

            CoffeeProduct coffeeProduct = new CoffeeProduct(
                coffeeRequest.SupplierGuid,
                coffeeRequest.Name,
                coffeeRequest.Origin,
                coffeeRequest.Roast,
                coffeeRequest.FlavorNotes,
                coffeeRequest.BagSize,
                coffeeRequest.PricePerSize);
            this.productRepository.Add(coffeeProduct);
            this.LogActivity(user, coffeeProduct);
            return coffeeProduct;

        }

        private void LogActivity(User user, CoffeeProduct coffeeProduct)
        {
            ActivityLogEntry log = new ActivityLogEntry(Guid.NewGuid(), user.ID, user.Email, "Add Coffee Product", DateTime.UtcNow, $"Supplier {user.Email} added coffee product {coffeeProduct.Name}");
            this.activityLogRepository.Add(log);
        }

        private void ValidateAddCoffee(AddCoffee coffeeRequest)
        {
            if (coffeeRequest == null)
            {
                throw new Exception("coffee request cannot be null");
            }

            if (coffeeRequest.SupplierGuid == Guid.Empty)
            {
                throw new Exception("supplier guid cannot be empty");
            }

            if (string.IsNullOrEmpty(coffeeRequest.Name))
            {
                throw new Exception("coffee name cannot be null or empty");
            }

            if (string.IsNullOrEmpty(coffeeRequest.Origin))
            {
                throw new Exception("coffee origin cannot be null or empty");
            }

            if (coffeeRequest.BagSize.Count == 0)
            {
                throw new Exception("at least one bag size must be specified");
            }

            if (coffeeRequest.PricePerSize <= 0)
            {
                throw new Exception("price per size must be greater than zero");
            }

            foreach (int size in coffeeRequest.BagSize)
            {
                if (size <= 0)
                {
                    throw new Exception("bag size must be greater than zero");
                }
            }
        }
    }
}
