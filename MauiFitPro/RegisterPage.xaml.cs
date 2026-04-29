using System.Text.RegularExpressions;

namespace MauiFitPro.Pages;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        string username = usernameEntry.Text;
        string email = emailEntry.Text;
        string number = numberEntry.Text;
        string password = passwordEntry.Text;
        string confirmPassword = confirmPasswordEntry.Text;

        // Username
        if (string.IsNullOrWhiteSpace(username))
        {
            await DisplayAlert("Error", "Username is required.", "OK");
            return;
        }

        // Email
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

        // Number
        if (string.IsNullOrWhiteSpace(number))
        {
            await DisplayAlert("Error", "Phone number is required.", "OK");
            return;
        }

        if (number.Length < 10)
        {
            await DisplayAlert("Error", "Invalid phone number.", "OK");
            return;
        }

        // Password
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

        // Confirm Password
        if (password != confirmPassword)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        // Terms checkbox
        if (!termsCheckBox.IsChecked)
        {
            await DisplayAlert("Error", "You must accept the Terms and Conditions.", "OK");
            return;
        }

        // Success
        await DisplayAlert("Success", "Registration Successful!", "OK");

        await Shell.Current.GoToAsync("//LoginPage");
    }

    private bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private async void OnLoginTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }
}