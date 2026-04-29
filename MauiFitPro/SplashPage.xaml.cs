namespace MauiFitPro.Pages;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();

        // Navigate after 2 seconds
        Dispatcher.StartTimer(TimeSpan.FromSeconds(2), () =>
        {
            Shell.Current.GoToAsync("//LoginPage");
            return false;
        });
    }
}