using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Authentication
{
    public class ThirdPartyAuthenticator
    {
        private Dictionary<string, string> passwordsByEmail = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public void RegisterCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Email and password cannot be empty.");
            }

            if (passwordsByEmail.ContainsKey(email))
            {
                throw new ArgumentException("Email is already registered. Please use a different email.");
            }

            this.passwordsByEmail.Add(email, password);
        }

        public bool ValidateCredentials(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (this.passwordsByEmail.TryGetValue(email, out string storedPassword))
            {
                return storedPassword == password;
            }

            return false;
        }
    }
}
