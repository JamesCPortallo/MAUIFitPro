using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace MauiFitPro.Pages
{
    public partial class CommunityPage : ContentPage
    {
        public ObservableCollection<CommunityFeedItem> FeedItems { get; set; }

        public CommunityPage()
        {
            InitializeComponent();

            FeedItems = new ObservableCollection<CommunityFeedItem>
            {
                new CommunityFeedItem
                {
                    ProfileImage = "herchel_c.jpg", // or use a placeholder
                    UserName = "Herchel C.",
                    ActivityText = "finished Sun Salutation!",
                    StreakText = "15 High Fives"
                },
                new CommunityFeedItem
                {
                    ProfileImage = "herchel_c.jpg",
                    UserName = "Herchel C.",
                    ActivityText = "finished Sun Salutation!",
                    StreakText = "15 High Fives"
                },
                new CommunityFeedItem
                {
                    ProfileImage = "herchel_c.jpg",
                    UserName = "Herchel C.",
                    ActivityText = "finished Sun Salutation!",
                    StreakText = "15 High Fives"
                },
                new CommunityFeedItem
                {
                    ProfileImage = "herchel_c.jpg",
                    UserName = "Herchel C.",
                    ActivityText = "finished Sun Salutation!",
                    StreakText = "15 High Fives"
                },
                new CommunityFeedItem
                {
                    ProfileImage = "herchel_c.jpg",
                    UserName = "Herchel C.",
                    ActivityText = "finished Sun Salutation!",
                    StreakText = "15 High Fives"
                }
            };

            BindingContext = this;
        }
    }

    // Model for Community Feed
    public class CommunityFeedItem
    {
        public string ProfileImage { get; set; } = "default_avatar.png";
        public string UserName { get; set; } = string.Empty;
        public string ActivityText { get; set; } = string.Empty;
        public string StreakText { get; set; } = string.Empty;
    }
}