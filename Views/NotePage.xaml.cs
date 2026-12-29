using NotesChernyavski.Models;

namespace NotesChernyavski.Views;

public partial class NotePage : ContentPage
{
    private readonly string _directory;
    private readonly string _filePath;

    public NotePage()
    {
        InitializeComponent();

        var note = new Note();
        BindingContext = note;

        _directory = FileSystem.AppDataDirectory;
        _filePath = Path.Combine(_directory, note.FileName);

        LoadNote();
    }

    private Note CurrentNote => (Note)BindingContext;

    private void LoadNote()
    {
        if (File.Exists(_filePath))
        {
            CurrentNote.Text = File.ReadAllText(_filePath);
            ResultLabel.Text = CurrentNote.Text;
            // Console.WriteLine("\n\n\n\n\n" + CurrentNote.Text + "\n\n\n\n\n");
            EditBuffer.Text = CurrentNote.Text;
        }
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        File.WriteAllText(_filePath, CurrentNote.Text);
        ResultLabel.Text = CurrentNote.Text;
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }

        CurrentNote.Text = string.Empty;
        ResultLabel.Text = string.Empty;
        EditBuffer.Text = string.Empty;
    }
}
