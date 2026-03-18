namespace ToDoMaui_Listview
{
    public partial class CompletedPage : ContentPage
    {
        public CompletedPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CompletedListView.ItemsSource = null;
            CompletedListView.ItemsSource = UserStore.CompletedItems;
        }

        private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is ToDoClass selected)
            {
                CompletedListView.SelectedItem = null;
                await Navigation.PushAsync(new EditCompletedPage(selected));
            }
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is ToDoClass item)
            {
                UserStore.CompletedItems.Remove(item);
                CompletedListView.ItemsSource = null;
                CompletedListView.ItemsSource = UserStore.CompletedItems;
            }
        }
    }
}