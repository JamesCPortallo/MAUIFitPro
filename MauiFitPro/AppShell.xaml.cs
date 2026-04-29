using MauiFitPro.Pages;

namespace MauiFitPro
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // 🔹 Register ONLY pages you navigate to manually (outside TabBar or via GoToAsync)

            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(ForgotPage), typeof(ForgotPage));
            Routing.RegisterRoute(nameof(SplashPage), typeof(SplashPage));

            // Optional: only needed if you navigate to these from inside pages (not tabs)
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            Routing.RegisterRoute(nameof(WorkoutsPage), typeof(WorkoutsPage));
            Routing.RegisterRoute(nameof(SchedulePage), typeof(SchedulePage));
            Routing.RegisterRoute(nameof(ProgressPage), typeof(ProgressPage));
            Routing.RegisterRoute(nameof(CommunityPage), typeof(CommunityPage));

        }
    }
}