public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public List<string> Permissions { get; set; }
}
public partial class Program
{
    public static List<User> Users = new List<User>
    {
        new User { Id = 1, Username = "alia", Password = "123", Role = "Admin", Permissions = new List<string> { "CreateDoc", "DeleteDoc" } }
    };
}
public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}