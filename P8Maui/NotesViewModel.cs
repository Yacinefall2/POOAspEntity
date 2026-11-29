using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace P8Maui;

public class NotesViewModel : INotifyPropertyChanged
{
    readonly string fileName = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");
    string text = "";
    string status = "";
    public event PropertyChangedEventHandler? PropertyChanged;
    public string Text { get => text; set { text = value; Changed(); } }
    public string Status { get => status; private set { status = value; Changed(); } }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public NotesViewModel()
    {
        if (File.Exists(fileName)) text = File.ReadAllText(fileName);
        SaveCommand = new Command(async () =>
        {
            try { await File.WriteAllTextAsync(fileName, Text); Status = "Note enregistrée."; }
            catch (IOException) { Status = "Impossible d’enregistrer la note."; }
        });
        DeleteCommand = new Command(() =>
        {
            try { if (File.Exists(fileName)) File.Delete(fileName); Text = ""; Status = "Note effacée."; }
            catch (IOException) { Status = "Impossible d’effacer la note."; }
        });
    }

    void Changed([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
