namespace ToDoIvan.Services;

public class AuthService
{
    private readonly string username = "ivan";
    private readonly string password = "1234";

    public bool Login(string user, string pass)
    {
        return user == username && pass == password;
    }
}
