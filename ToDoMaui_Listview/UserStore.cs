using System.Collections.Generic;

namespace ToDoMaui_Listview
{
    public class UserModel
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public static class UserStore
    {
        public static Dictionary<string, UserModel> Users = new Dictionary<string, UserModel>();
        public static UserModel CurrentUser { get; set; }
        public static List<ToDoClass> TodoItems { get; set; } = new List<ToDoClass>();
        public static List<ToDoClass> CompletedItems { get; set; } = new List<ToDoClass>();
        public static int NextId { get; set; } = 1;
    }
}