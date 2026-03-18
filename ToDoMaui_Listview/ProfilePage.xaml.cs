namespace ToDoMaui_Listview
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (UserStore.CurrentUser != null)
            {
                UsernameLabel.Text = UserStore.CurrentUser.Username;
                EmailLabel.Text = UserStore.CurrentUser.Email;
            }
        }

        private void OnSignOutClicked(object sender, EventArgs e)
        {
            UserStore.CurrentUser = null;
            UserStore.TodoItems.Clear();
            UserStore.CompletedItems.Clear();
            Application.Current.MainPage = new NavigationPage(new SignInPage());
        }
    }
}