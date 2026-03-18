namespace ToDoMaui_Listview
{
    public partial class EditTodoPage : ContentPage
    {
        private ToDoClass _item;

        public EditTodoPage(ToDoClass item)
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

        private async void OnCompleteClicked(object sender, EventArgs e)
        {
            _item.status = "completed";
            UserStore.TodoItems.Remove(_item);
            UserStore.CompletedItems.Add(_item);
            await Navigation.PopAsync();
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            UserStore.TodoItems.Remove(_item);
            await Navigation.PopAsync();
        }
    }
}