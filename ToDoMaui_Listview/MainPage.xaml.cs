using System.Collections.ObjectModel;

namespace ToDoMaui_Listview;

public partial class MainPage : ContentPage
{
    private ObservableCollection<ToDoClass> toDoList = new ObservableCollection<ToDoClass>();
    private ToDoClass? selectedItem = null;
    private int nextId = 1;

    public MainPage()
    {
        InitializeComponent();
        todoLV.ItemsSource = toDoList;
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        string title = titleEntry.Text?.Trim() ?? "";
        string detail = detailsEditor.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(title)) { DisplayAlert("Validation", "Please enter a title.", "OK"); return; }
        toDoList.Add(new ToDoClass { id = nextId++, title = title, detail = detail });
        ClearInputs();
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is ToDoClass tapped)
        {
            selectedItem = tapped;
            titleEntry.Text = tapped.title;
            detailsEditor.Text = tapped.detail;
            addBtn.IsVisible = false;
            editBtn.IsVisible = true;
            cancelBtn.IsVisible = true;
        }
        todoLV.SelectedItem = null;
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e) { }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedItem == null) return;
        string title = titleEntry.Text?.Trim() ?? "";
        string detail = detailsEditor.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(title)) { DisplayAlert("Validation", "Title cannot be empty.", "OK"); return; }
        selectedItem.title = title;
        selectedItem.detail = detail;
        int index = toDoList.IndexOf(selectedItem);
        if (index >= 0) { toDoList.RemoveAt(index); toDoList.Insert(index, selectedItem); }
        CancelEdit(sender, e);
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        selectedItem = null;
        ClearInputs();
        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }

    private void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is Button btn && int.TryParse(btn.ClassId, out int id))
        {
            var item = toDoList.FirstOrDefault(t => t.id == id);
            if (item != null) { if (selectedItem?.id == id) CancelEdit(sender, e); toDoList.Remove(item); }
        }
    }

    private void ClearInputs()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;
    }
}
