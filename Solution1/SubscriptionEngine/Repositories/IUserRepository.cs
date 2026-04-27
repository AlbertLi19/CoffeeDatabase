using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public interface IUserRepository
    {
        void Add(User user);

        User GetUserByID(Guid id);

        User GetByEmail(string email);

        bool UserExistsByEmail(string email);

        List<User> GetAllUsers();
    }
}
