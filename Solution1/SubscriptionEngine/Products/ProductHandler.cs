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

        public CoffeeProduct AddCoffee(User user, AddCoffee coffee)
        {
            throw new NotImplementedException();
        }
    }
}
