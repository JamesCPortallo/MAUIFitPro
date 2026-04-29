namespace MauiFitPro.Pages;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();
    }
    private async void GoSchedule(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SchedulePage");
    }

    private async void GoWorkouts(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WorkoutsPage");
    }

    private async void GoCommunity(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//CommunityPage");
    }

    private async void GoProfilePage(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//ProfilePage");
    }

    private async void OpenBreakfast(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NutritionModal("Breakfast"));
    }

    private async void OpenLunch(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NutritionModal("Lunch"));
    }

    private async void OpenDinner(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NutritionModal("Dinner"));
    }

    private async void OpenSnack(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NutritionModal("Snack"));
    }
}