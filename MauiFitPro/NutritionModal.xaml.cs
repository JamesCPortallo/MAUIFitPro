namespace MauiFitPro.Pages;

public partial class NutritionModal : ContentPage
{
    public NutritionModal(string mealType)
    {
        InitializeComponent();

        MealTitle.Text = "Nutrition Log";
        SectionTitle.Text = mealType;
    }

    private async void CloseModal(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private async void OnSave(object sender, EventArgs e)
    {
        await DisplayAlert("Saved", "Nutrition saved!", "OK");
        await Navigation.PopModalAsync();
    }
}