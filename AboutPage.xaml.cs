namespace NotesChernyavski
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage()
        {
            InitializeComponent();
        }

        private async void OnOpenSiteClicked(object? sender, EventArgs e)
        {
            await Launcher.Default.OpenAsync("https://learn.microsoft.com/dotnet/maui/");
        }
    }
}
