namespace ToDoMaui_Listview
{
    public partial class SignInPage : ContentPage
    {
        public SignInPage()
        {
            InitializeComponent();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            string email = EmailEntry.Text?.Trim();
            string password = PasswordEntry.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ErrorLabel.Text = "⚠️ Please fill in all fields.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (!UserStore.Users.ContainsKey(email))
            {
                ErrorLabel.Text = "⚠️ No account found. Please sign up.";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (UserStore.Users[email].Password != password)
            {
                ErrorLabel.Text = "⚠️ Incorrect password.";
                ErrorLabel.IsVisible = true;
                return;
            }

            UserStore.CurrentUser = UserStore.Users[email];
            Application.Current.MainPage = new AppShell();
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }
    }
}