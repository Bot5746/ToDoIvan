using Microsoft.Maui.Controls;
using ToDoIvan.Services;

namespace ToDoIvan;

public partial class MainPage : ContentPage
{
    private readonly AuthService _auth;

    public MainPage()
    {
        InitializeComponent();
        _auth = App.Services.GetService<AuthService>()!;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        var user = UsernameEntry.Text;
        var pass = PasswordEntry.Text;

        if (_auth.Login(user ?? string.Empty, pass ?? string.Empty))
        {
            await Navigation.PushAsync(new ToDoPage());
            UsernameEntry.Text = string.Empty;
            PasswordEntry.Text = string.Empty;
        }
        else
        {
            ErrorLabel.Text = "Neispravno korisničko ime ili lozinka";
            ErrorLabel.IsVisible = true;
        }
    }
}
