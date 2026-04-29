using System;
using Microsoft.Maui.Storage;
namespace MauiFitPro.Pages;

public partial class ProgressPage : ContentPage
{
    private string selectedImagePath;

    public ProgressPage()
    {
        InitializeComponent();
    }

    private void OnUpdateProgress(object sender, EventArgs e)
    {
        if (double.TryParse(WeightEntry.Text, out double weight))
        {
            DisplayAlert("Updated", $"Weight updated: {weight} kg", "OK");
        }
        else
        {
            DisplayAlert("Error", "Enter a valid weight", "OK");
        }
    }

    private async void OnPickImage(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Select Image",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                selectedImagePath = result.FullPath;
                await DisplayAlert("Selected", result.FileName, "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnSave(object sender, EventArgs e)
    {
        await DisplayAlert("Saved", "Progress saved successfully!", "OK");
        await Navigation.PopModalAsync();
    }
}