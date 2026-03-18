namespace ToDoMaui_Listview
{
    public partial class TodoPage : ContentPage
    {
        public TodoPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            TodoListView.ItemsSource = null;
            TodoListView.ItemsSource = UserStore.TodoItems;
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddTodoPage());
        }

        private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is ToDoClass selected)
            {
                TodoListView.SelectedItem = null;
                await Navigation.PushAsync(new EditTodoPage(selected));
            }
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is ToDoClass item)
            {
                UserStore.TodoItems.Remove(item);
                TodoListView.ItemsSource = null;
                TodoListView.ItemsSource = UserStore.TodoItems;
            }
        }

        private void OnCompleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is ToDoClass item)
            {
                item.status = "completed";
                UserStore.TodoItems.Remove(item);
                UserStore.CompletedItems.Add(item);
                TodoListView.ItemsSource = null;
                TodoListView.ItemsSource = UserStore.TodoItems;
            }
        }
    }
}