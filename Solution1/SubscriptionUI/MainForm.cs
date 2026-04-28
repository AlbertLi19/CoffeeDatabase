namespace SubscriptionUI
{
    public partial class MainForm : Form
    {
        private WinFormsApplicationContext applicationContext;

        public MainForm(WinFormsApplicationContext winFormsApplicationContext)
        {
            this.applicationContext = winFormsApplicationContext;
            InitializeComponent();
        }

        private void RegistrationButton_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(this.applicationContext);
            registerForm.ShowDialog();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm(this.applicationContext);
            loginForm.ShowDialog();
        }
    }
}
