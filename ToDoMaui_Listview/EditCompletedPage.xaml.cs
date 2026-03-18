namespace ToDoMaui_Listview
{
    public partial class EditCompletedPage : ContentPage
    {
        private ToDoClass _item;

        public EditCompletedPage(ToDoClass item)
        {
            InitializeComponent();
            _item = item;
            TitleEntry.Text = item.item_name;
            DetailsEditor.Text = item.item_description;
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            _item.item_name = TitleEntry.Text?.Trim();
            _item.item_description = DetailsEditor.Text?.Trim();
            await Navigation.PopAsync();
        }

        private async void OnIncompleteClicked(object sender, EventArgs e)
        {
            _item.status = "pending";
            UserStore.CompletedItems.Remove(_item);
            UserStore.TodoItems.Add(_item);
            await Navigation.PopAsync();
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            UserStore.CompletedItems.Remove(_item);
            await Navigation.PopAsync();
        }
    }
}