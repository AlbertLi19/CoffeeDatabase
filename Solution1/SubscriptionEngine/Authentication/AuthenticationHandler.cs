using SubscriptionEngine.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SubscriptionEngine.Authentication
{
    public class AuthenticationHandler
    {
        private ThirdPartyAuthenticator authenticator;

        private IUserRepository userRepository;

        public AuthenticationHandler(ThirdPartyAuthenticator authenticator, IUserRepository userRepository)
        {
            this.authenticator = authenticator;
            this.userRepository = userRepository;
        }

        public User Login(string email, string password)
        {
            bool validCredentials = this.authenticator.ValidateCredentials(email, password);

            if (!validCredentials)
            {
                throw new Exception("Invalid email or password.");
            }

            return this.userRepository.GetByEmail(email);
        }
    }
}
