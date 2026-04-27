using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private List<User> users = new List<User>();

        public void Add(User user)
        {
            users.Add(user);
        }

        public User GetUserByID(Guid id)
        {
            try
            {
                return this.users.SingleOrDefault(u => u.ID == id) ?? throw new KeyNotFoundException($"User with ID {id} not found.");
            }
            catch
            {
                return null;
            }
        }

        public User GetByEmail(string email)
        {
            try
            {
                return this.users.SingleOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)) ?? throw new KeyNotFoundException($"User with email {email} not found.");
            }
            catch
            {
                return null;
            }
        }

        public bool UserExistsByEmail(string email)
        {
            return this.users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public List<User> GetAllUsers()
        {
            return users;
        }
    }
}
