namespace MauiFitPro.Pages;
public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        //await Navigation.PopAsync();
         await Shell.Current.GoToAsync("///MainTabs");
    }
}