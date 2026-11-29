namespace P8Maui;

public class AboutPage : ContentPage
{
    public AboutPage()
    {
        Title = "À propos";
        Content = new VerticalStackLayout
        {
            Padding = 30, Spacing = 15,
            Children =
            {
                new Label { Text = "P8Maui – Yacine Fall", FontSize = 24 },
                new Label { Text = "Exercices du parcours .NET MAUI : Phoneword, notes XAML et MVVM, calcul de pourboire, navigation Shell et contacts SQLite." }
            }
        };
    }
}
