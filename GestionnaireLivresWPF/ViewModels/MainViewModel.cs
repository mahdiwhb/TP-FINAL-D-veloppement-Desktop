namespace GestionnaireLivresWPF.ViewModels
{
    using Models;
    using Data;
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows.Input;

    public class MainViewModel : BaseViewModel
    {
        private readonly LivreRepository _repository;
        private ObservableCollection<Livre> _allLivres;
        private ObservableCollection<Livre> _livres;
        private Livre? _livreSelectionne;
        private string _titre = "";
        private string _auteur = "";
        private int _annee;
        private string _genre = "Autre";
        private bool _lu;
        private string _termeRecherche = "";
        private int _totalLivres;
        private int _livresLus;
        private double _pourcentageLus;

        public MainViewModel()
        {
            _repository = new LivreRepository();
            _allLivres = new ObservableCollection<Livre>();
            _livres = new ObservableCollection<Livre>();

            ChargerLivres();

            AjouterCommand = new RelayCommand(_ => Ajouter(), _ => CanAjouter());
            ModifierCommand = new RelayCommand(_ => Modifier(), _ => CanModifier());
            SupprimerCommand = new RelayCommand(_ => Supprimer(), _ => CanSupprimer());
            RechercherCommand = new RelayCommand(_ => Rechercher());
            ExporterCSVCommand = new RelayCommand(_ => ExporterCSV());
        }

        public ICommand AjouterCommand { get; set; }
        public ICommand ModifierCommand { get; set; }
        public ICommand SupprimerCommand { get; set; }
        public ICommand RechercherCommand { get; set; }
        public ICommand ExporterCSVCommand { get; set; }

        public ObservableCollection<Livre> Livres
        {
            get => _livres;
            set => SetProperty(ref _livres, value);
        }

        public Livre? LivreSelectionne
        {
            get => _livreSelectionne;
            set
            {
                SetProperty(ref _livreSelectionne, value);
                if (value != null)
                {
                    Titre = value.Titre;
                    Auteur = value.Auteur;
                    Annee = value.Annee;
                    Genre = value.Genre;
                    Lu = value.Lu;
                }
            }
        }

        public string Titre
        {
            get => _titre;
            set => SetProperty(ref _titre, value);
        }

        public string Auteur
        {
            get => _auteur;
            set => SetProperty(ref _auteur, value);
        }

        public int Annee
        {
            get => _annee;
            set => SetProperty(ref _annee, value);
        }

        public string Genre
        {
            get => _genre;
            set => SetProperty(ref _genre, value);
        }

        public bool Lu
        {
            get => _lu;
            set => SetProperty(ref _lu, value);
        }

        public string TermeRecherche
        {
            get => _termeRecherche;
            set
            {
                SetProperty(ref _termeRecherche, value);
                Rechercher();
            }
        }

        public int TotalLivres
        {
            get => _totalLivres;
            set => SetProperty(ref _totalLivres, value);
        }

        public int LivresLus
        {
            get => _livresLus;
            set => SetProperty(ref _livresLus, value);
        }

        public double PourcentageLus
        {
            get => _pourcentageLus;
            set => SetProperty(ref _pourcentageLus, value);
        }

        private void ChargerLivres()
        {
            _allLivres.Clear();
            var loadedLivres = _repository.GetAll();
            foreach (var livre in loadedLivres)
            {
                _allLivres.Add(livre);
            }
            Rechercher();
            CalculerStatistiques();
        }

        private void Rechercher()
        {
            Livres.Clear();

            var resultats = string.IsNullOrWhiteSpace(TermeRecherche)
                ? _allLivres
                : _allLivres.Where(l =>
                    l.Titre.Contains(TermeRecherche, StringComparison.OrdinalIgnoreCase) ||
                    l.Auteur.Contains(TermeRecherche, StringComparison.OrdinalIgnoreCase));

            foreach (var livre in resultats.ToList())
            {
                Livres.Add(livre);
            }
        }

        private void Ajouter()
        {
            if (!ValidateForm())
                return;

            var livre = new Livre
            {
                Titre = Titre,
                Auteur = Auteur,
                Annee = Annee,
                Genre = Genre,
                Lu = Lu
            };

            _repository.Add(livre);
            ChargerLivres();
            ClearForm();
        }

        private void Modifier()
        {
            if (LivreSelectionne == null || !ValidateForm())
                return;

            LivreSelectionne.Titre = Titre;
            LivreSelectionne.Auteur = Auteur;
            LivreSelectionne.Annee = Annee;
            LivreSelectionne.Genre = Genre;
            LivreSelectionne.Lu = Lu;

            _repository.Update(LivreSelectionne);
            ChargerLivres();
            ClearForm();
        }

        private void Supprimer()
        {
            if (LivreSelectionne != null)
            {
                _repository.Delete(LivreSelectionne.Id);
                ChargerLivres();
                ClearForm();
            }
        }

        private void ExporterCSV()
        {
            var dlg = new System.Windows.Forms.SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = "livres.csv"
            };

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _repository.ExportToCSV(dlg.FileName);
                System.Windows.MessageBox.Show("Fichier CSV exporté avec succès!");
            }
        }

        private void CalculerStatistiques()
        {
            TotalLivres = _allLivres.Count;
            LivresLus = _allLivres.Count(l => l.Lu);
            PourcentageLus = TotalLivres > 0 ? (LivresLus * 100.0) / TotalLivres : 0;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(Titre) || Titre.Length < 2)
            {
                System.Windows.MessageBox.Show("Le titre doit contenir au moins 2 caractères.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(Auteur) || Auteur.Length < 2)
            {
                System.Windows.MessageBox.Show("L'auteur doit contenir au moins 2 caractères.");
                return false;
            }
            if (Annee < 1800 || Annee > DateTime.Now.Year)
            {
                System.Windows.MessageBox.Show($"L'année doit être entre 1800 et {DateTime.Now.Year}.");
                return false;
            }
            if (string.IsNullOrEmpty(Genre))
            {
                System.Windows.MessageBox.Show("Veuillez sélectionner un genre.");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            Titre = "";
            Auteur = "";
            Annee = DateTime.Now.Year;
            Genre = "Autre";
            Lu = false;
            LivreSelectionne = null;
        }

        private bool CanAjouter() => true;
        private bool CanModifier() => LivreSelectionne != null;
        private bool CanSupprimer() => LivreSelectionne != null;
    }
}
