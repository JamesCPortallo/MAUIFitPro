using System.Text.RegularExpressions;

namespace MauiFitPro.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            string email = emailEntry?.Text ?? string.Empty;
            string password = passwordEntry?.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                await DisplayAlert("Error", "Email is required.", "OK");
                return;
            }

            if (!IsValidEmail(email))
            {
                await DisplayAlert("Error", "Invalid email format.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Password is required.", "OK");
                return;
            }

            if (password.Length < 6)
            {
                await DisplayAlert("Error", "Password must be at least 6 characters.", "OK");
                return;
            }

            // Show success
            await DisplayAlert("Success", "Login Successful!", "OK");

            // Small delay prevents navigation crash on some devices
            await Task.Delay(300);

            // Navigate safely
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//MainTabs");
            }
            else
            {
                await DisplayAlert("Error", "Navigation failed.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Something went wrong:\n{ex.Message}", "OK");
        }
    }

    private bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private async void OnRegisterTapped(object sender, EventArgs e)
    {
        if (Shell.Current != null)
            await Shell.Current.GoToAsync("RegisterPage");
    }

    private async void OnForgotTapped(object sender, EventArgs e)
    {
        if (Shell.Current != null)
            await Shell.Current.GoToAsync("ForgotPage");
    }
    private bool isPasswordHidden = true;

    private void OnTogglePassword(object sender, EventArgs e)
    {
        isPasswordHidden = !isPasswordHidden;

        passwordEntry.IsPassword = isPasswordHidden;

        if (sender is ImageButton btn)
        {
            btn.Source = isPasswordHidden ? "openeye.png" : "closeeye.png";
        }
    }
}