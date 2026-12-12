using NotesChernyavski.Models;

namespace NotesChernyavski.Views;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
        BindingContext = new About();
    }

    private async void OnOpenSiteClicked(object? sender, EventArgs e)
    {
        var model = (About)BindingContext;
        await Launcher.Default.OpenAsync(model.Url);
    }
}
