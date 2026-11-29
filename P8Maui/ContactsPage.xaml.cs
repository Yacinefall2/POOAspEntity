namespace P8Maui;

public partial class ContactsPage : ContentPage
{
    readonly PersonRepository repository = new(Path.Combine(FileSystem.AppDataDirectory, "contacts.db3"));
    public ContactsPage() { InitializeComponent(); }
    protected override async void OnAppearing() { base.OnAppearing(); await Refresh(); }
    async void OnRefresh(object? sender, EventArgs e) => await Refresh();
    async Task Refresh()
    {
        try { PeopleList.ItemsSource = await repository.GetAllPeople(); }
        catch (Exception) { StatusLabel.Text = "Impossible de lire les contacts."; }
    }
    async void OnAdd(object? sender, EventArgs e)
    {
        AddButton.IsEnabled = false;
        try
        {
            await repository.AddNewPerson(NameInput.Text ?? "");
            NameInput.Text = "";
            StatusLabel.Text = "Contact enregistré.";
            await Refresh();
        }
        catch (ArgumentException ex) { StatusLabel.Text = ex.Message; }
        catch (Exception) { StatusLabel.Text = "Impossible d’enregistrer le contact."; }
        finally { AddButton.IsEnabled = true; }
    }
}
