using NUnit.Framework;
using SubscriptionEngine;
using SubscriptionEngine.Repositories;
using SubscriptionEngine.AccountManagement;

namespace SubscriptionTests
{
    public class AccountTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void NormalCaseRegisterToActivityLog()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.Customer, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            List<ActivityLogEntry> logs = activityLogRepository.GetByUserID(newUser.ID);
            Assert.That(logs, Has.Count.EqualTo(1));
            Assert.That(logs[0].UserID, Is.EqualTo(newUser.ID));
            Assert.That(logs[0].Activity, Is.EqualTo("Register"));
        }

        [Test]
        public void NormalCaseRegisterCustomer()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.Customer, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<Customer>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        [Test]
        public void NormalCaseRegisterAdmin()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SystemAdministrator, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<SystemAdministrator>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        [Test]
        public void NormalCaseRegisterSubscriptionManager()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SubscriptionManager, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<SubscriptionManager>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        [Test]
        public void NormalCaseRegisterSupplier()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.Supplier, "testemail@gmail.com");
            User newUser = accountHandler.Register(registrationRequest);
            Assert.That(newUser, Is.TypeOf<Supplier>());
            Assert.That(newUser.Email, Is.EqualTo("testemail@gmail.com"));
            Assert.That(userRepository.GetByEmail("testemail@gmail.com"), Is.SameAs(newUser));
        }

        [Test]
        public void ExceptionalCaseRegisterBlankEmail()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SystemAdministrator, string.Empty);
            Assert.Throws<ArgumentException>(() => accountHandler.Register(registrationRequest));
        }

        [Test]
        public void ExceptionalCaseRegisterEmailAlreadyExists()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository);
            RegistrationRequest registrationRequest = CreateRegistrationRequest(UserRole.SystemAdministrator, "test@gmail.com");
            RegistrationRequest dupeRequest = CreateRegistrationRequest(UserRole.Customer, "test@gmail.com");
            accountHandler.Register(registrationRequest);
            Assert.Throws<InvalidOperationException>(() => accountHandler.Register(dupeRequest));
        }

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
