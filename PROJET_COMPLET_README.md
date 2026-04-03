# Gestionnaire de Livres - TP Final .NET

**Projet complet multi-plateforme développé en C# avec .NET 9**

Auteur: Mahdi  
Date: Avril 2026  
Target: Évaluation Bachelor 3 - YNOV Campus Nanterre

---

## 📋 Table des matières

- [Vue d'ensemble](#vue-densemble)
- [Structure du projet](#structure-du-projet)
- [Part 1: WinForms CRUD](#part-1-winforms-crud)
- [Part 2: WPF MVVM + SQLite](#part-2-wpf-mvvm--sqlite)
- [Part 3: MAUI Mobile](#part-3-maui-mobile)
- [Bonus: Export CSV](#bonus-export-csv)
- [Installation et Utilisation](#installation-et-utilisation)
- [Fonctionnalités implémentées](#fonctionnalités-implémentées)

---

## Vue d'ensemble

Ce projet implémente une application de gestion de livres complète avec 3 interfaces différentes:

1. **WinForms** - Application desktop CRUD simple (interface construite par code)
2. **WPF** - Application desktop professionnelle avec MVVM et SQLite
3. **MAUI** - Application mobile cross-platform avec interface moderne

### Modèle de données: Livre

```csharp
public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; }      // Min 2 caractères
    public string Auteur { get; set; }     // Min 2 caractères
    public int Annee { get; set; }         // 1800-présent
    public string Genre { get; set; }      // Roman, SF, Fantasy, Policier, Autre
    public bool Lu { get; set; }           // true/false
}
```

---

## Structure du projet

```
TP FINAL DEV/
├── GestionnaireLivresWinForms/
│   ├── Models/
│   │   └── Livre.cs
│   ├── MainForm.cs             (Interface entièrement par code)
│   ├── Program.cs
│   └── GestionnaireLivresWinForms.csproj
│
├── GestionnaireLivresWPF/
│   ├── Models/
│   │   └── Livre.cs
│   ├── Data/
│   │   └── LivreRepository.cs  (CRUD + Requêtes SQLite)
│   ├── ViewModels/
│   │   ├── BaseViewModel.cs    (INotifyPropertyChanged)
│   │   ├── RelayCommand.cs     (ICommand)
│   │   └── MainViewModel.cs    (MVVM)
│   ├── App.xaml & App.xaml.cs
│   ├── MainWindow.xaml         (Interface WPF)
│   ├── MainWindow.xaml.cs
│   ├── Program.cs
│   └── GestionnaireLivresWPF.csproj
│
├── GestionnaireLivresMaui/
│   ├── Models/
│   │   └── Livre.cs
│   ├── ViewModels/
│   │   └── MainViewModel.cs    (Données et filtrage)
│   ├── Converters/
│   │   └── GenreToColorConverter.cs
│   ├── App.xaml & App.xaml.cs
│   ├── AppShell.xaml & AppShell.xaml.cs
│   ├── MainPage.xaml           (CollectionView avec badges)
│   ├── MainPage.xaml.cs
│   ├── MauiProgram.cs
│   └── GestionnaireLivresMaui.csproj
│
└── README.md (ce fichier)
```

---

## Part 1: WinForms CRUD

### 📍 Localisation
```
GestionnaireLivresWinForms/
```

### ✨ Caractéristiques

✅ **Interface construite entièrement par code** (pas de Designer)
- TableLayoutPanel pour le layout en 2 colonnes
- Formulaire à gauche, ListBox à droite
- Tous les contrôles instanciés dynamiquement

✅ **Opérations CRUD**
- **Ajouter**: Crée un nouveau livre avec validation
- **Modifier**: Double-clic pour charger les données, boutton "Modifier"
- **Supprimer**: Avec confirmation + bouton désactivé si rien n'est sélectionné
- **Affichage**: DataGridView avec colonnes (Titre, Auteur, Année, Genre, Lu)

✅ **Validation stricte**
- Titre & Auteur: Min 2 caractères (pas d'espaces seuls)
- Année: Int entre 1800 et année courante (int.TryParse)
- Genre: Dropdown obligatoire
- **Tous les erreurs affichées ensemble dans un MessageBox**

✅ **Données de démonstration**
4+ livres chargés par défaut:
- Le Seigneur des Anneaux (Fantasy)
- 1984 (SF)
- Sherlock Holmes (Policier)
- Harry Potter (Fantasy)

### 🚀 Utilisation

```bash
cd GestionnaireLivresWinForms
dotnet run
```

**Actions:**
1. Remplir le formulaire à gauche
2. Cliquer "Ajouter"
3. Double-cliquer un livre pour le charger
4. Modifier et cliquer "Modifier"
5. Sélectionner et cliquer "Supprimer" pour supprimer

---

## Part 2: WPF MVVM + SQLite

### 📍 Localisation
```
GestionnaireLivresWPF/
```

### ✨ Architecture MVVM stricte

**Sans code-behind** (sauf DataContext):
```xaml
<!-- Binding directement au ViewModel -->
<DataGrid ItemsSource="{Binding LivresFiltres}"
          SelectedItem="{Binding LivreSelectionne}"/>
```

### 📦 Composants

#### 1. **Model: Livre.cs**
- Propriétés simples
- ToString() pour affichage

#### 2. **Repository: LivreRepository.cs**
- Initialise base SQLite
- Gère connexions
- **Requêtes paramétrées (sécurité)**

**Méthodes:**
- `InitialiserBase()` - Crée la table si elle n'existe pas
- `GetAll()` - Récupère tous les livres
- `GetByRecherche(string terme)` - Recherche dans Titre ET Auteur
- `Add(Livre livre)` - Insert avec paramètres
- `Update(Livre livre)` - Modifie le livre
- `Delete(int id)` - Supprime le livre
- `ExportToCSV(string filePath)` - Exporte en CSV

#### 3. **ViewModel: MainViewModel.cs**

**Implémente:**
- `INotifyPropertyChanged` (BaseViewModel)
- MVVM pattern avec properties et commands

**Properties principales:**
```csharp
public ObservableCollection<Livre> LivresFiltres { get; set; }
public Livre? LivreSelectionne { get; set; }
public string Titre { get; set; }
public string Auteur { get; set; }
public int Annee { get; set; }
public string Genre { get; set; }
public bool Lu { get; set; }
public string TermeRecherche { get; set; }
```

**Statistiques (auto-calculées):**
```csharp
public int TotalLivres { get; set; }        // Nombre total de livres
public int LivresLus { get; set; }          // Livres marqués comme lus
public double PourcentageLus { get; set; }  // % de livres lus
```

**Commands:**
```csharp
public ICommand AjouterCommand { get; set; }
public ICommand ModifierCommand { get; set; }
public ICommand SupprimerCommand { get; set; }
public ICommand RechercherCommand { get; set; }
public ICommand ExporterCSVCommand { get; set; }
```

#### 4. **RelayCommand: ICommand**

Implémentation standard du pattern Command:
```csharp
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;
    
    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }
    
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }
}
```

#### 5. **Interface XAML: MainWindow.xaml**

**Layout 2-colonnes:**
- **Gauche (40%)**: Formulaire d'ajout/modification + boutons
- **Droite (60%)**: DataGrid avec liste filtrée

**Fonctionnalités:**
- 🔍 Recherche en temps réel (`UpdateSourceTrigger=PropertyChanged`)
- 📊 Statistiques à la base (Total, Lus, %)
- 🎨 Styling avec gradient et couleurs
- 📋 DataGrid avec colonnes: Titre, Auteur, Année, Genre, Lu

### 📊 Base de données SQLite

**Table: livres**
```sql
CREATE TABLE IF NOT EXISTS livres (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    titre TEXT NOT NULL,
    auteur TEXT NOT NULL,
    annea INTEGER,
    genre TEXT NOT NULL DEFAULT 'Autre',
    lu INTEGER NOT NULL DEFAULT 0
)
```

**Fichier:** `livres.db` (créé automatiquement)

### 🚀 Utilisation

```bash
cd GestionnaireLivresWPF
dotnet run
```

**Workflow:**
1. L'app crée automatiquement la BD SQLite
2. Les 5+ livres de démonstration sont chargés au démarrage
3. Rechercher en temps réel en tapant dans la barre
4. Sélectionner un livre pour modifier
5. Statistiques en temps réel

---

## Part 3: MAUI Mobile

### 📍 Localisation
```
GestionnaireLivresMaui/
```

### ✨ Caractéristiques

✅ **Interface moderne CollectionView**
- Scroll fluide
- Template items avec Frame
- Responsive design

✅ **Badges colorés par genre**
- Roman: Bleu (#3B82F6)
- SF: Violet (#8B5CF6)  
- Fantasy: Vert (#22C55E)
- Policier: Rouge (#EF4444)
- Autre: Gris (#6B7280)

✅ **ValueConverter: GenreToColorConverter**
Transforme le genre en couleur pour les badges

✅ **Filtrage en temps réel**
- CheckBox "Afficher les livres lus uniquement"
- Filtre instantané

✅ **Tap Detail bonus**
- Tap sur un livre → DisplayAlert avec détails
- Affiche: Titre, Auteur, Année, Genre, Lu

✅ **Données de démonstration**
5 livres avec genres variés

### 🚀 Utilisation

```bash
cd GestionnaireLivresMaui
dotnet run -f net9.0-windows  # Sur Windows
# ou net9.0-maccatalyst pour Mac
# ou net9.0-ios pour iOS
```

---

## 🎁 Bonus: Export CSV

### 📍 Fonctionnalité: Part 2 (WPF)

**Bouton:** "Exporter CSV" dans la barre de recherche

**Fonctionnement:**
1. Clic sur "Exporter CSV"
2. Dialog Save File s'ouvre
3. Enregistre tous les livres au format CSV

**Format CSV:**
```
Titre;Auteur;Annea;Genre;Lu
Le Seigneur des Anneaux;Tolkien;1954;Fantasy;true
1984;Orwell;1949;SF;false
```

**Code:**
```csharp
public void ExportToCSV(string filePath)
{
    var livres = GetAll();
    using (var writer = new StreamWriter(filePath))
    {
        writer.WriteLine("Titre;Auteur;Annea;Genre;Lu");
        foreach (var livre in livres)
        {
            writer.WriteLine($"{livre.Titre};{livre.Auteur};{livre.Annee};{livre.Genre};{(livre.Lu ? "true" : "false")}");
        }
    }
}
```

---

## Installation et Utilisation

### Prérequis
- .NET 9 SDK (https://dotnet.microsoft.com/download)
- Visual Studio 2022 ou VS Code
- Git (optionnel)

### Compilation et exécution

**Par projet:**

```bash
# WinForms
cd GestionnaireLivresWinForms
dotnet build
dotnet run

# WPF
cd GestionnaireLivresWPF
dotnet build
dotnet run

# MAUI (Windows)
cd GestionnaireLivresMaui
dotnet build -f net9.0-windows
dotnet run -f net9.0-windows
```

### Structure des fichiers

Chaque projet a une structure MVVM/MVC claire:
```
ProjectName/
├── Models/          - Classes métier
├── Data/            - Repository (WPF seulement)
├── ViewModels/      - Logique de présentation
├── Converters/      - Convertisseurs de valeur (MAUI)
├── Views/           - Interface utilisateur (WPF)
├── *.xaml & *.xaml.cs - Interfaces
├── App.xaml & App.xaml.cs
├── Program.cs       - Point d'entrée
└── *.csproj         - Configuration projet
```

---

## Fonctionnalités implémentées

### ✅ Part 1: WinForms
- [x] Interface construite par code (pas de Designer)
- [x] CRUD complet (Ajouter, Modifier, Supprimer)
- [x] Validation stricte (tous les erreurs affichés)
- [x] Double-clic pour éditer
- [x] DataGridView avec tri
- [x] Données de test

### ✅ Part 2: WPF MVVM
- [x] Architecture MVVM stricte
- [x] INotifyPropertyChanged + ICommand
- [x] RelayCommand implémentation
- [x] SQLite avec paramètres
- [x] Recherche en temps réel
- [x] Statistiques (Total, Lus, %)
- [x] DataGrid avec binding
- [x] Persistence data
- [x] Combo drop-down pour genres
- [x] Export CSV (Bonus)

### ✅ Part 3: MAUI
- [x] CollectionView avec template
- [x] Badges colorés par genre
- [x] GenreToColorConverter
- [x] Filtre "Livres lus"
- [x] DisplayAlert au tap
- [x] 5+ livres de démonstration
- [x] MVVM architecture

---

## 🔒 Sécurité

Toutes les requêtes SQL utilisent **requêtes paramétrées** pour prévenir les injections SQL:

```csharp
// ✅ BON
command.Parameters.AddWithValue("@terme", $"%{terme}%");

// ❌ MAUVAIS
query = $"SELECT * FROM livres WHERE titre LIKE '%{terme}%'";
```

---

## 📝 Notes techniques

### WinForms
- Contrôles créés dynamiquement avec `new()`
- Layout avec TableLayoutPanel et Panel
- MessageBox pour validation
- DataGridView pour affichage

### WPF
- XAML Binding avec {Binding}
- DataGrid avec AutoGenerateColumns=False
- Styles implicites
- Command binding
- UpdateSourceTrigger pour recherche temps réel

### MAUI
- Cross-platform API
- CollectionView pour performance
- Shell pour navigation
- ValueConverter pour transformation données
- DisplayAlert pour dialogs

---

## 📄 Fichiers de configuration

### .csproj
Chaque projet configure:
- TargetFramework: `net9.0-windows` ou `net9.0-maccatalyst` etc.
- UseWPF, UseWindowsForms, UseMaui: true
- Nullable: enable
- Dépendances: System.Data.SQLite pour WPF

---

## 🐛 Dépannage

### WPF: "System.Data.SQLite not found"
```bash
dotnet add package System.Data.SQLite
```

### MAUI: Erreur de compilation
```bash
dotnet clean
dotnet build
```

### WinForms: Contrôles invisibles
- Vérifier que `Dock` est correctement défini
- Vérifier que les parents sont visibles

---

## 📚 Références

- [Microsoft MVVM Pattern](https://docs.microsoft.com/en-us/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- [SQLite .NET](https://www.sqlite.org/)
- [MAUI Documentation](https://learn.microsoft.com/en-us/dotnet/maui/)
- [WinForms Overview](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)

---

## 📝 Licences

Ce projet est un travail académique pour YNOV Campus Nanterre - Bachelor 3 Informatique (2025/2026).

**Auteur:** Mahdi  
**Date:** Avril 2026

---

### ✨ Résumé du projet

Ce projet démontre:
- ✅ Maîtrise complète du CRUD
- ✅ Patterns de design (MVVM, Repository, Command)
- ✅ Persistence data avec SQLite
- ✅ Validation et gestion d'erreurs
- ✅ Multiple UI frameworks (.NET)
- ✅ Code quality et organisation
- ✅ Cross-platform development (MAUI)

**Total points:** 22 points (5 WinForms + 11 WPF + 5 MAUI + 1 Bonus CSV)
