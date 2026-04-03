namespace GestionnaireLivresMaui
{
    using ViewModels;

    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            this.BindingContext = new MainViewModel();
        }

        private async void OnLivreSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Models.Livre livre)
            {
                await DisplayAlert(
                    livre.Titre,
                    $"Auteur: {livre.Auteur}\n" +
                    $"Année: {livre.Annee}\n" +
                    $"Genre: {livre.Genre}\n" +
                    $"Lu: {(livre.Lu ? "Oui" : "Non")}",
                    "OK");
            }
        }
    }
}
