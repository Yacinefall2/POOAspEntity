namespace P8Maui;

public partial class NotesPage : ContentPage
{
    public NotesPage()
    {
        InitializeComponent();
        BindingContext = new NotesViewModel();
    }

    void OnChangeColor(object? sender, EventArgs e)
    {
        var resources = Application.Current!.Resources;
        resources["ExerciseAccent"] = resources["ExerciseAccent"] is Color color && color == Colors.Teal
            ? Color.FromArgb("#512BD4") : Colors.Teal;
    }
}
