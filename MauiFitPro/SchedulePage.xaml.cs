using System;

namespace MauiFitPro.Pages;

public partial class SchedulePage : ContentPage
{
    private string selectedColor = "Blue";

    public SchedulePage()
    {
        InitializeComponent();

        // Prevent null crash during initialization
        if (WorkoutDatePicker != null)
            UpdateMonthLabel(WorkoutDatePicker.Date);
    }

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        UpdateMonthLabel(e.NewDate);
    }

    private void UpdateMonthLabel(DateTime date)
    {
        if (MonthLabel != null)
            MonthLabel.Text = date.ToString("MMMM yyyy");
    }

    private void OnColorSelected(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            selectedColor = btn.Text;

            // Reset styles
            BlueBtn.Opacity = 0.5;
            GreenBtn.Opacity = 0.5;
            RedBtn.Opacity = 0.5;

            // Highlight selected
            btn.Opacity = 1;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var date = WorkoutDatePicker.Date;
        var exercise = ExerciseEntry.Text;

        if (string.IsNullOrWhiteSpace(exercise))
        {
            await DisplayAlert("Error", "Please enter an exercise.", "OK");
            return;
        }

        await DisplayAlert("Saved",
            $"Date: {date:MMMM dd, yyyy}\nExercise: {exercise}\nColor: {selectedColor}",
            "OK");
    }

    private async void CloseModal(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}