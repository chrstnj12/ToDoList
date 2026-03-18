namespace ToDoMaui_Listview
{
    public partial class SignUpPage : ContentPage
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();
            string password = PasswordEntry.Text;
            string confirm = ConfirmPasswordEntry.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                ErrorLabel.Text = "⚠️ Please fill in all fields.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!email.Contains("@"))
            {
                ErrorLabel.Text = "⚠️ Enter a valid email address.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (password.Length < 6)
            {
                ErrorLabel.Text = "⚠️ Password must be at least 6 characters.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (password != confirm)
            {
                ErrorLabel.Text = "⚠️ Passwords do not match.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (UserStore.Users.ContainsKey(email))
            {
                ErrorLabel.Text = "⚠️ An account with this email already exists.";
                ErrorLabel.IsVisible = true;
                return;
            }

            var newUser = new UserModel { Username = username, Email = email, Password = password };
            UserStore.Users[email] = newUser;
            UserStore.CurrentUser = newUser;

            Application.Current.MainPage = new AppShell();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}