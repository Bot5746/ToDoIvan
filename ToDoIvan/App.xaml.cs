using Microsoft.Maui.Controls;
using System;

namespace ToDoIvan;

public partial class App : Application
{
    public static IServiceProvider Services { get; set; }

    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        Services = serviceProvider;
        MainPage = new NavigationPage(new MainPage());
    }
}
