namespace MauiFitPro.Pages;

public partial class ForgotPage : ContentPage
{
    public ForgotPage()
    {
        InitializeComponent();
    }

    private async void OnSendOtp(object sender, EventArgs e)
    {
        await DisplayAlert("OTP", "OTP Sent to Email", "OK");
    }

    private async void OnChangePassword(object sender, EventArgs e)
    {
        await DisplayAlert("Success", "Password Changed", "OK");
        await Shell.Current.GoToAsync("//LoginPage");
    }
}