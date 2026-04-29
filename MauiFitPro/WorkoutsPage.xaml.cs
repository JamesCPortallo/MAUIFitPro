using System.Collections.ObjectModel;

namespace MauiFitPro.Pages;

public partial class WorkoutsPage : ContentPage
{
    public ObservableCollection<Workout> Workouts { get; set; }

    public WorkoutsPage()
    {
        InitializeComponent();

        // Sample data (replace later with DB/API)
        Workouts = new ObservableCollection<Workout>
        {
            new Workout { Name = "High Plank", Description = "20–30 sec, Beginner", Image = "workout.jpg" },
            new Workout { Name = "Push Ups", Description = "10 reps, Beginner", Image = "workout.jpg" },
            new Workout { Name = "Squats", Description = "15 reps, Beginner", Image = "workout.jpg" },
            new Workout { Name = "Jumping Jacks", Description = "30 sec, Beginner", Image = "workout.jpg" },
            new Workout { Name = "Mountain Climbers", Description = "20 sec, Beginner", Image = "workout.jpg" }
        };

        BindingContext = this;
    }

    // CLOSE MODAL
    private async void CloseModal(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    // START SESSION BUTTON
    private async void OnStartSession(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is Workout workout)
        {
            await DisplayAlert("Workout Started", $"{workout.Name} session started!", "OK");
        }
    }
}


// MODEL
public class Workout
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Image { get; set; }
}