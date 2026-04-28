using SubscriptionEngine.AccountManagement;
using SubscriptionEngine.Authentication;
using SubscriptionEngine.Repositories;

namespace SubscriptionUI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            WinFormsApplicationContext applicationContext = BuildApplicationContext();
            Application.Run(new MainForm(applicationContext));
        }

        private static WinFormsApplicationContext BuildApplicationContext()
        {
            InMemoryUserRepository userRepository = new InMemoryUserRepository();
            InMemoryActivityLogRepository activityLogRepository = new InMemoryActivityLogRepository();
            ThirdPartyAuthenticator authenticator = new ThirdPartyAuthenticator();
            AuthenticationHandler authenticationHandler = new AuthenticationHandler(authenticator, userRepository);
            AccountHandler accountHandler = new AccountHandler(userRepository, activityLogRepository, authenticator);
            return new WinFormsApplicationContext(accountHandler, authenticationHandler);
        }
    }
}