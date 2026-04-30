using NUnit.Framework;
using SubscriptionEngine;
using SubscriptionEngine.Repositories;
using SubscriptionEngine.AccountManagement;
using SubscriptionEngine.Authentication;

namespace SubscriptionTests
{
    /// <summary>
    /// Represents account tests.
    /// </summary>
    public class AccountTests
    {
        /// <summary>
        /// Stores the user repository.
        /// </summary>
        private InMemoryUserRepository userRepository;

        /// <summary>
        /// Stores the activity log repository.
        /// </summary>
        private InMemoryActivityLogRepository activityLogRepository;

        /// <summary>
        /// Stores the authenticator.
        /// </summary>
        private ThirdPartyAuthenticator authenticator;

        /// <summary>
        /// Stores the account handler.
        /// </summary>
        private AccountHandler accountHandler;

        /// <summary>
        /// Executes the setup operation.
        /// </summary>
        [SetUp]
        public void Setup()
        {

            userRepository = new InMemoryUserRepository();
            activityLogRepository = new InMemoryActivityLogRepository();
            authenticator = new ThirdPartyAuthenticator();

            accountHandler = new AccountHandler(userRepository, activityLogRepository, authenticator);
        }

        /// <summary>
        /// Executes the normal case register to activity log operation.
        /// </summary>
        [Test]
        public void NormalCaseRegisterToActivityLog()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.Customer, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            List<ActivityLogEntry> logs = activityLogRepository.GetByUserID(newUser.ID);
            Assert.That(logs, Has.Count.EqualTo(1));
            Assert.That(logs[0].UserID, Is.EqualTo(newUser.ID));
            Assert.That(logs[0].Activity, Is.EqualTo("User Registration"));
        }

        /// <summary>
        /// Executes the normal case register customer operation.
        /// </summary>
        [Test]
        public void NormalCaseRegisterCustomer()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.Customer, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<Customer>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        /// <summary>
        /// Executes the normal case register admin operation.
        /// </summary>
        [Test]
        public void NormalCaseRegisterAdmin()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SystemAdministrator, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<SystemAdministrator>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        /// <summary>
        /// Executes the normal case register subscription manager operation.
        /// </summary>
        [Test]
        public void NormalCaseRegisterSubscriptionManager()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SubscriptionManager, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<SubscriptionManager>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        /// <summary>
        /// Executes the normal case register supplier operation.
        /// </summary>
        [Test]
        public void NormalCaseRegisterSupplier()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.Supplier, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<Supplier>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        /// <summary>
        /// Executes the exceptional case register blank email operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseRegisterBlankEmail()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SystemAdministrator, string.Empty);
            Assert.Throws<System.Exception>(() => accountHandler.Register(registrationRequest));
        }

        /// <summary>
        /// Executes the exceptional case register email already exists operation.
        /// </summary>
        [Test]
        public void ExceptionalCaseRegisterEmailAlreadyExists()
        {
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SystemAdministrator, "test@gmail.com");
            RegistrationRequest dupeRequest = CreateRegistrationRequest(UserRole.Customer, "test@gmail.com");
            accountHandler.Register(registrationRequest);
            Assert.Throws<System.Exception>(() => accountHandler.Register(dupeRequest));
        }

        /// <summary>
        /// Executes the create registration request operation.
        /// </summary>
        /// <param name="role">The role.</param>
        /// <param name="email">The email.</param>
        /// <returns>The result of the create registration request operation.</returns>
        private static RegistrationRequest CreateRegistrationRequest(UserRole role, string email)
        {
            return new RegistrationRequest
            {
                Name = "Test User",
                DateOfBirth = new DateTime(2000,1,1),
                Email = email,
                Password = "abcdef",
                ShippingAddress = "123 Test Street",
                PaymentInformation = "4111111111111111",
                Role = role,
            };
        }
    }
}
