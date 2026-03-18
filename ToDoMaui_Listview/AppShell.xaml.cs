namespace ToDoMaui_Listview
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute(nameof(AddTodoPage), typeof(AddTodoPage));
            Routing.RegisterRoute(nameof(EditTodoPage), typeof(EditTodoPage));
            Routing.RegisterRoute(nameof(EditCompletedPage), typeof(EditCompletedPage));
        }
    }
}