namespace GestionnaireLivresMaui.ViewModels
{
    using Models;
    using System.Linq;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class MainViewModel : INotifyPropertyChanged
    {
        private bool _showReadOnly;
        private ObservableCollection<Livre> _livresFiltres;

        public MainViewModel()
        {
            // Initialiser les données
            Livres = new ObservableCollection<Livre>
            {
                new Livre { Id = 1, Titre = "Le Seigneur des Anneaux", Auteur = "Tolkien", Annee = 1954, Genre = "Fantasy", Lu = true },
                new Livre { Id = 2, Titre = "1984", Auteur = "Orwell", Annee = 1949, Genre = "SF", Lu = false },
                new Livre { Id = 3, Titre = "Sherlock Holmes", Auteur = "Conan Doyle", Annee = 1887, Genre = "Policier", Lu = true },
                new Livre { Id = 4, Titre = "Harry Potter", Auteur = "J.K. Rowling", Annee = 1997, Genre = "Fantasy", Lu = false },
                new Livre { Id = 5, Titre = "Fondation", Auteur = "Isaac Asimov", Annee = 1951, Genre = "SF", Lu = true }
            };

            _livresFiltres = new ObservableCollection<Livre>(Livres);
            _showReadOnly = false;
        }

        public ObservableCollection<Livre> Livres { get; set; }

        public ObservableCollection<Livre> LivresFiltres
        {
            get => _livresFiltres;
            set
            {
                _livresFiltres = value;
                OnPropertyChanged();
            }
        }

        public bool ShowReadOnly
        {
            get => _showReadOnly;
            set
            {
                _showReadOnly = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            LivresFiltres.Clear();
            var filtered = ShowReadOnly ? Livres.Where(l => l.Lu) : Livres;
            foreach (var livre in filtered)
            {
                LivresFiltres.Add(livre);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
