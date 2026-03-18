namespace ToDoMaui_Listview
{
    public partial class AddTodoPage : ContentPage
    {
        public AddTodoPage()
        {
            InitializeComponent();
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            string title = TitleEntry.Text?.Trim();
            string details = DetailsEditor.Text?.Trim();

            if (string.IsNullOrEmpty(title))
            {
                ErrorLabel.Text = "⚠️ Title is required.";
                ErrorLabel.IsVisible = true;
                return;
            }

            var newItem = new ToDoClass
            {
                item_id = UserStore.NextId++,
                item_name = title,
                item_description = details ?? "",
                status = "pending",
                user_id = 1
            };

            UserStore.TodoItems.Add(newItem);
            await Navigation.PopAsync();
        }
    }
}