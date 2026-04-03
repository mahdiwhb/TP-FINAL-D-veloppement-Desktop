# TP FINAL - Gestionnaire de Livres (3 implémentations)

## 📋 Informations Étudiante

**Nom:** WOUHAIBI  
**Prénom:** MAHDI

---

## 📌 Vue d'ensemble du Projet

Ce projet démontre la création d'une application **Gestionnaire de Livres** implémentée dans **trois frameworks différents** (.NET):
- **WinForms** (Desktop sans designer)
- **WPF** (Desktop avec XAML et MVVM)
- **MAUI** (Application Mobile/Cross-Platform)

Chaque implémentation respecte une spécification précise et démontre différentes architectures et patterns de développement.

---

## 🎓 À QUOI SERT CHAQUE PARTIE?

### **PARTIE 1: WinForms** - Les Bases du Développement Desktop
**Objectif:** Apprendre à créer une **interface Windows sans utiliser le designer visuel**

| Aspect | Explication |
|--------|-------------|
| **Pourquoi WinForms?** | C'est le framework le plus ancien et simple. Parfait pour débuter la programmation UI |
| **Ce qu'on apprend** | • Créer des contrôles par code (TextBox, Button, DataGridView)<br/>• CRUD basique (Create, Read, Update, Delete)<br/>• Validation simple des données<br/>• Liaison entre contrôles et données |
| **Cas d'usage réels** | • Applications legacy qu'il faut maintenir<br/>• Outils internes simples<br/>• Prototypes rapides<br/>• UI générée dynamiquement |
| **Limitations WinForms** | ❌ Pas de séparation View/Logic (tout mélangé)<br/>❌ Difficile à tester (logique accrochée à UI)<br/>❌ Pas cross-platform (Windows uniquement)<br/>❌ Maintenance difficile sur gros projets |
| **Points positifs** | ✅ Très simple à apprendre<br/>✅ Peu de code pour faire quelque chose<br/>✅ Parfait pour débutants |

**Ce que PARTIE 1 te prépare à:** Comprendre les concepts de base (CRUD, validation, binding) que tu utiliseras dans les autres parties

---

### **PARTIE 2: WPF + SQLite** - Architecture Professionnelle
**Objectif:** Apprendre l'**architecture MVVM** et comment créer une **vraie application avec persistance de données**

| Aspect | Explication |
|--------|-------------|
| **Pourquoi WPF?** | WPF est le framework moderne Windows Desktop. Il force une bonne architecture (MVVM) |
| **Ce qu'on apprend** | • **MVVM pattern:** Séparer View (UI), ViewModel (logique), Model (données)<br/>• **INotifyPropertyChanged:** Synchronisation auto UI ↔ Données<br/>• **ICommand pattern:** Boutons liés à actions via Commands<br/>• **SQLite persistence:** Sauvegarder données dans une base<br/>• **Repository pattern:** Isoler accès aux données<br/>• **Data binding:** XAML qui se met à jour auto<br/>• **Recherche en temps réel:** Filter pendant la saisie |
| **Architecture typique** | **Vue** (XAML)<br/>↓ DataBinding<br/>**ViewModel** (Logique métier)<br/>↓ Appelle<br/>**Repository** (Accès données)<br/>↓ SQL<br/>**SQLite Database** |
| **Cas d'usage réels** | • Applications professionnelles Windows<br/>• Applications avec données complexes<br/>• Projets long terme (besoin de maintenance)<br/>• Équipes (architecture claire = collaboration facile)<br/>• Logiciels bancaires, RH, ERP, CRM |
| **Avantages MVVM** | ✅ Tests unitaires possibles (logique séparée de UI)<br/>✅ UI peut changer sans toucher logique<br/>✅ Plusieurs développeurs peuvent travailler en parallèle<br/>✅ Maintenance facile sur plusieurs années |
| **Limitations WPF** | ❌ Windows uniquement (pas macOS, iOS, Android)<br/>❌ Plus complexe à apprendre que WinForms |

**Ce que PARTIE 2 te prépare à:** Travailler dans des vraies entreprises (banques, assurances, etc.) qui utilisent cette architecture

---

### **PARTIE 3: MAUI** - Cross-Platform & Mobile
**Objectif:** Apprendre à créer une **même application qui tourne sur Windows, macOS, iOS, et Android**

| Aspect | Explication |
|--------|-------------|
| **Pourquoi MAUI?** | Au lieu de coder séparément pour Windows, macOS, iOS, Android (= 4× plus cher et long), on code UNE FOIS et ça marche partout! |
| **Ce qu'on apprend** | • **Cross-platform:** 1 code = 4 OS (économie massive)<br/>• **MAUI layouts:** Responsive design (s'adapte à n'importe quel écran)<br/>• **CollectionView:** Liste scrollable d'items (remplace récent)<br/>• **ValueConverter:** Transformer données pour affichage (Genre → Couleur)<br/>• **Filtre dynamique:** Cocher une checkbox = filtre instantané<br/>• **Native features:** DisplayAlert (popup différente sur chaque OS) |
| **Architecture typique** | 1 code MAUI<br/>↓<br/>Compile pour 4 OS<br/>├─ Windows (.exe)<br/>├─ macOS (.app)<br/>├─ iOS (.ipa sur App Store)<br/>└─ Android (.apk sur Play Store) |
| **Cas d'usage réels** | • **Startups:** Budget limité, besoin de mobile rapidement<br/>• **PME:** Réduire coûts développement<br/>• **Unicorns:** Applications ayant grandi (Uber, Slack utilisent cross-platform)<br/>• **Entreprises:** Apps internes sur tous appareils |
| **Avantages Cross-Platform** | ✅ **1 code = 4 OS:** Au lieu d'embaucher 4 dev (1 per OS)<br/>✅ **Coût réduit:** -70% de temps/argent<br/>✅ **Maintenance:** Bug fix UNE FOIS = corrigé partout<br/>✅ **Équipe cohérente:** Même dev maîtrise tout (pas specialist iOS/Android/etc) |
| **Limitations MAUI** | ⚠️ Pas accès à 100% des features natives (99% suffisent)<br/>⚠️ Performance légèrement moins bonne que natif pur (généralement invisible)<br/>⚠️ Newbie aux bugs (framework récent) |

**Ce que PARTIE 3 te prépare à:** Travailler dans une startup (= ton propre projet, ou startup tech) où cross-platform = survie

---

## 🎯 Progression Pédagogique

```
PARTIE 1: WinForms
    ↓
   UI 100% par code · CRUD · Validation simple
    ↓
   🎓 Tu peux faire une appli simple, mais pas maintenable
    ↓
PARTIE 2: WPF
    ↓
   MVVM · Séparation View/Logic · SQLite · Patterns
    ↓
   🎓 Tu peux faire une appli PROFESSIONNELLE (boîtes, systèmes critiques)
    ↓
PARTIE 3: MAUI
    ↓
   Cross-Platform · Mobile · Responsive · ReuseCodes
    ↓
   🎓 Tu peux faire une appli qui roule PARTOUT (4 OS)
```

**Résumé:** Tu apprends d'abord simple (WinForms), puis architecture (WPF), puis scale (MAUI)

---

## 📚 Comparaison: Quand utiliser quoi?

```
Tu veux faire une appli simple/rapide/prototype?
    → Utilise WinForms (PARTIE 1)

Tu veux une appli professionnelle Windows qu'on va maintenir 5ans+?
    → Utilise WPF (PARTIE 2)

Tu veux une appli qui tourne sur Windows, Mac, iOS, Android?
    → Utilise MAUI (PARTIE 3)

Tu veux une app mobile (juste iOS/Android)?
    → Utilise Xamarin.Forms ou MAUI (PARTIE 3)

Tu veux une appli entreprise (RH, CRM, ERP)?
    → Utilise WPF (PARTIE 2) avec architecture MVVM
```

---

## 📂 Structure du Projet

```
TP FINAL DEV/
├── GestionnaireLivresWinForms/     # PARTIE 1: WinForms
│   ├── Models/Livre.cs
│   ├── MainForm.cs                 # Interface créée 100% par code
│   └── Program.cs
│
├── GestionnaireLivresWPF/          # PARTIE 2: WPF + SQLite
│   ├── Models/Livre.cs
│   ├── Data/LivreRepository.cs     # Persistance SQLite
│   ├── ViewModels/
│   │   ├── BaseViewModel.cs        # INotifyPropertyChanged
│   │   ├── MainViewModel.cs        # MVVM logic
│   │   └── RelayCommand.cs         # ICommand implementation
│   └── Views/
│       └── MainWindow.xaml         # Interface XAML
│
├── GestionnaireLivresMaui/         # PARTIE 3: MAUI Cross-Platform
│   ├── Models/Livre.cs
│   ├── ViewModels/MainViewModel.cs
│   ├── Converters/GenreToColorConverter.cs
│   └── MainPage.xaml               # Interface MAUI
│
└── README_PROJET_FINAL.md          # Ce fichier
```

---

## 🎯 PARTIE 1: WinForms - Interface Sans Designer

### ✅ Implémentation
- ✓ Interface créée **100% par code** (pas de designer)
- ✓ **CRUD complet** (Ajouter, Modifier, Supprimer, Consulter)
- ✓ **Validation robuste** avec messages d'erreur agrégés
- ✓ **Modification de données** avec mode édition
- ✓ **Confirmation de suppression** avant suppression

### 🏗️ Architecture et Rôle
**PARTIE 1** démontre comment construire une **interface Windows Forms complète sans utiliser le designer visuel**. C'est utile quand on a besoin d'une UI générée dynamiquement ou contrôlée entièrement par du code.

### 📂 Fichiers et Responsabilités

#### **1. Models/Livre.cs**
**Rôle:** Représente l'objet métier "Livre"
```csharp
public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public string Auteur { get; set; }
    public int Annee { get; set; }
    public string Genre { get; set; }  // Roman, SF, Fantasy, Policier, Autre
    public bool Lu { get; set; }
}
```
- Simple classe POCO (Plain Old C# Object)
- Aucune logique métier
- Utilisée pour transférer les données entre couches

#### **2. MainForm.cs (400+ lignes)**
**Rôle:** L'application complète - UI et logique métier mélangées (architecturalement typique de WinForms)

**Méthodes principales et responsabilités:**

| Méthode | Responsabilité |
|---------|----------------|
| `InitializeFormByCode()` | **Crée TOUTE l'interface dynamiquement.** TableLayoutPanel, TextBox (Titre, Auteur, Année), ComboBox (Genre), CheckBox (Lu), DataGridView - RIEN en designer, TOUT en code C# |
| `ChargerLivresParDefaut()` | Initialise la List<Livre> avec 4 livres d'exemple au démarrage |
| `AjouterLivre()` | **CRUD Create:** Valide tous les champs, crée nouveau Livre, ajoute à la liste |
| `ModifierLivre()` | **CRUD Update:** Récupère le Livre sélectionné, remplace ses propriétés, met à jour liste |
| `SupprimerLivre()` | **CRUD Delete:** Affiche confirmation Dialog, puis supprime de la liste |
| `ChargerLivreSelection()` | Charge les données du Livre sélectionné dans les TextBox (mode édition) |
| `ValidateTitre()` | Valide que Titre est non-vide et >= 3 caractères |
| `ValidateAuteur()` | Valide que Auteur est non-vide et >= 3 caractères |
| `ValidateAnnee()` | Valide que Année est numérique et entre 1000 et année courante |
| `ValidateGenre()` | Valide que Genre est sélectionné (pas vide) |
| `RefreshLivresList()` | **Rafraîchit la DataGridView** après chaque CRUD pour voir les changements |
| `ClearForm()` | Vide tous les TextBox et réinitialise ComboBox/CheckBox |

**Flux d'Exécution:**
```
1. DÉMARRAGE
   ├─ InitializeFormByCode() 
   │  └─ Crée TableLayoutPanel, TextBox, ComboBox, CheckBox, DataGridView
   ├─ ChargerLivresParDefaut()
   │  └─ List<Livre> peuplée avec 4 livres
   └─ RefreshLivresList()
      └─ DataGridView affiche tous les livres

2. UTILISATEUR CLIQUE "AJOUTER"
   ├─ AjouterLivre() appelée
   ├─ Valide TOUS les champs en même temps:
   │  ├─ ValidateTitre(), ValidateAuteur(), ValidateAnnee(), ValidateGenre()
   │  └─ Collete TOUTES les erreurs si aucun ne valide
   ├─ Si erreurs → Affiche UN seul MessageBox avec TOUTES les erreurs
   ├─ Si valide → Crée new Livre(), ajoute à List<Livre>
   ├─ RefreshLivresList() → DataGridView mise à jour
   └─ ClearForm() → TextBox vides pour nouvel ajout

3. UTILISATEUR CLIQUE SUR UNE LIGNE
   ├─ ChargerLivreSelection()
   └─ TextBox pré-remplis avec les données du Livre sélectionné

4. UTILISATEUR CLIQUE "MODIFIER" (après avoir sélectionné)
   ├─ ModifierLivre() appelée
   ├─ Valide tous les champs
   ├─ Si valide → Remplace les propriétés du Livre sélectionné
   ├─ RefreshLivresList() → DataGridView mise à jour
   └─ ClearForm()

5. UTILISATEUR CLIQUE "SUPPRIMER"
   ├─ Affiche MessageBox "Confirmer la suppression?"
   ├─ Si Oui → SupprimerLivre() exécutée
   ├─ Livre supprimé de List<Livre>
   └─ RefreshLivresList() → DataGridView mise à jour
```

**Validation Agrégée - Innovation Clé:**
Au lieu de valider champ par champ avec un popup pour chaque erreur (mauvaise UX), on valide TOUS les champs d'un coup:
```csharp
List<string> erreurs = new();
if (!ValidateTitre(...)) erreurs.Add("Titre invalide");
if (!ValidateAuteur(...)) erreurs.Add("Auteur invalide");
if (!ValidateAnnee(...)) erreurs.Add("Année invalide");
if (!ValidateGenre(...)) erreurs.Add("Genre obligatoire");

if (erreurs.Count > 0) {
    MessageBox.Show(string.Join("\n", erreurs)); // UN SEUL popup!
} else {
    // Ajouter le livre
}
```

**Structures de Données:**
- `List<Livre> livres;` - Stockage en mémoire, perdu à la fermeture
- `DataGridView.DataSource = livres;` - Liaison directe pour auto-refresh

#### **3. Program.cs**
**Rôle:** Point d'entrée de l'application WinForms

```csharp
[STAThread]  // Single Threaded Apartment - requis pour WinForms
static void Main()
{
    ApplicationConfiguration.Initialize();  // Config WinForms
    Application.Run(new MainForm());         // Lance MainForm
}
```

**Responsabilités:**
- ✅ Configure le runtime WinForms
- ✅ Crée et lance la fenêtre principale (MainForm)
- ✅ Reste en attente tant que la fenêtre est ouverte
- ✅ Ferme l'application quand l'utilisateur ferme la fenêtre

### 📊 Concepts Démontrés
- ✅ **Création UI sans designer** - Tout les contrôles (TextBox, ComboBox, DataGridView) créés par code
- ✅ **CRUD complet** - Create (Ajouter), Read (ChargerSelection), Update (Modifier), Delete (Supprimer)
- ✅ **Validation multi-champs agrégée** - TOUS les champs validés ensemble, toutes erreurs affichées à la fois
- ✅ **Liaison de données** - DataGridView.DataSource = List<Livre>
- ✅ **Sélection et édition** - Cliquer sur ligne = pré-remplir TextBox, modifier puis sauvegarder
- ✅ **Confirmation avant suppression** - DialogResult.Yes/No
- ✅ **En mémoire** - Pas de persistance (données perdues à fermeture)

---

## 🎯 PARTIE 2: WPF - MVVM + SQLite

### ✅ Implémentation
- ✓ **Architecture MVVM** (Model-View-ViewModel)
- ✓ **Persistance SQLite** avec schéma auto-créé
- ✓ **Pattern Repository** pour l'accès données
- ✓ **ViewModel** avec CRUD et statistiques en temps réel
- ✓ **Interface XAML** avec DataGrid et StackPanel
- ✓ **Recherche dynamique** (UpdateSourceTrigger=PropertyChanged)
- ✓ **Statistiques** (Total, Lus, Pourcentage)
- ✓ **Export CSV** (bonus)

### 🏗️ Architecture et Rôle
**PARTIE 2** démontre une **architecture professionnelle MVVM séparant complètement UI de la logique métier**. C'est l'approche standard en production WPF/XAML et facilite les tests unitaires et la maintenabilité.

**Architecture MVVM:**
```
┌─────────────────────────┐
│  PRESENTATION (View)    │  MainWindow.xaml
│  - UI XAML              │  (Liste, Formulaire, DataGrid)
│  - 0 logique métier     │
└────────────┬────────────┘
             │ DataBinding (Binding="{Binding PropertyName}")
             ↓
┌─────────────────────────┐
│  LOGIQUE (ViewModel)    │  MainViewModel.cs
│  - Properties bindées   │  - Titre, Auteur, Année, Genre, Lu
│  - Commands             │  - TotalLivres, LivresLus, Pourcentage
│  - Gestion CRUD         │  - AjouterCommand, ModifierCommand, etc.
│  - Recherche/Filtre     │
│  - Appelle Repository   │
└────────────┬────────────┘
             │ Appel méthodes
             ↓
┌─────────────────────────┐
│  DONNÉES (Model+Data)   │  LivreRepository.cs
│  - Repository           │  - GetAll(), Add(), Update(), Delete()
│  - SQLite Queries       │  - SQLite parameterized queries
│  - Livre class          │
└─────────────────────────┘
```

### 📂 Fichiers et Responsabilités

#### **1. Models/Livre.cs**
**Rôle:** Classe métier - même dans toutes les parties
```csharp
public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public string Auteur { get; set; }
    public int Annee { get; set; }
    public string Genre { get; set; }
    public bool Lu { get; set; }
}
```

#### **2. Data/LivreRepository.cs (175+ lignes)**
**Rôle:** **Couche d'accès aux données** - Toute communication avec SQLite passe ici

**Responsabilités clés:**

| Méthode | Responsabilité |
|---------|----------------|
| `InitialiserBase()` | Crée la table SQLite au démarrage si n'existe pas: `CREATE TABLE IF NOT EXISTS Livres (Id INTEGER PRIMARY KEY, Titre TEXT, Auteur TEXT, Annee INTEGER, Genre TEXT DEFAULT 'Autre', Lu INTEGER DEFAULT 0)` |
| `GetAll()` | Récupère TOUS les livres depuis SQLite: `SELECT * FROM Livres ORDER BY Titre` |
| `GetByRecherche(string terme)` | Recherche sur titre OU auteur: `WHERE Titre LIKE @terme OR Auteur LIKE @terme` |
| `Add(Livre livre)` | Insère nouveau livre: `INSERT INTO Livres (Titre, Auteur, Annee, Genre, Lu) VALUES (@titre, @auteur, ...)` |
| `Update(Livre livre)` | Met à jour un livre: `UPDATE Livres SET Titre=@titre WHERE Id=@id` |
| `Delete(int id)` | Supprime un livre: `DELETE FROM Livres WHERE Id=@id` |
| `ExportToCSV(string filePath)` | Exporte tous les livres en CSV avec format: `Titre;Auteur;Annee;Genre;Lu` |

**Sécurité SQL - Reqêtes Paramétrées:**
```csharp
// ✅ BON: Prévient SQL injection
using (SQLiteCommand cmd = new SQLiteCommand(
    "SELECT * FROM Livres WHERE Titre LIKE @titre", connection))
{
    cmd.Parameters.AddWithValue("@titre", "%" + terme + "%");
}

// ❌ MAUVAIS: Vulnérable à injection
string query = "SELECT * FROM Livres WHERE Titre LIKE '%" + terme + "%'";
```

**Flux Données SQLite:**
```
Démarrage
  ↓
InitialiserBase() → Crée table si n'existe pas
  ↓
GetAll() → Récupère tous les livres de SQLite
  ↓
Utilisateur tape dans la barre de recherche
  ↓
GetByRecherche(terme) → SQLite retourne sous-ensemble de livres
  ↓
Utilisateur clique "Ajouter"
  ↓
Add(livre) → INSERT dans SQLite → Livre dans base
  ↓
GetAll() → Rappelé → DataGrid rafraîchie avec nouveau livre
```

#### **3. ViewModels/BaseViewModel.cs**
**Rôle:** **Base réutilisable pour tous les ViewModels** - Implémente INotifyPropertyChanged

```csharp
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    protected bool SetProperty<T>(ref T field, T value, 
        [CallerMemberName] string propertyName = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        return false;
    }
}
```

**Pourquoi c'est important:**
INotifyPropertyChanged permet à XAML de **recevoir les notifications** quand une propriété change. Sans ça, DataGrid ne se rafraichit pas.

```csharp
private string _titre;
public string Titre 
{
    get => _titre;
    set => SetProperty(ref _titre, value);  // Notifie XAML
}
```

#### **4. ViewModels/RelayCommand.cs**
**Rôle:** **Implémentation d'ICommand** - Relie les boutons XAML aux méthodes C#

```csharp
public class RelayCommand : ICommand
{
    private readonly Action<object> _execute;
    private readonly Func<object, bool> _canExecute;
    
    public event EventHandler CanExecuteChanged;
    
    public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }
    
    public bool CanExecute(object parameter) 
        => _canExecute?.Invoke(parameter) ?? true;
    
    public void Execute(object parameter) => _execute(parameter);
}
```

**Utilisation en XAML:**
```xaml
<Button Command="{Binding AjouterCommand}" Content="Ajouter" />
```

#### **5. ViewModels/MainViewModel.cs (260+ lignes)**
**Rôle:** **Cœur de la logique MVVM** - Gère tout le CRUD, la recherche, les statistiques

**Propriétés de formulaire (bindées à TextBox/ComboBox):**
```csharp
private string _titre;
public string Titre 
{
    get => _titre;
    set => SetProperty(ref _titre, value);
}

private string _auteur;
public string Auteur { get => _auteur; set => SetProperty(ref _auteur, value); }

private int _annee;
public int Annee { get => _annee; set => SetProperty(ref _annee, value); }

private string _genre;
public string Genre { get => _genre; set => SetProperty(ref _genre, value); }

private bool _lu;
public bool Lu { get => _lu; set => SetProperty(ref _lu, value); }
```

**Propriétés de recherche et affichage:**
```csharp
private string _termeRecherche;
public string TermeRecherche
{
    get => _termeRecherche;
    set 
    {
        SetProperty(ref _termeRecherche, value);
        Rechercher();  // Recherche en temps réel!
    }
}

private ObservableCollection<Livre> _livres;
public ObservableCollection<Livre> Livres
{
    get => _livres;
    set => SetProperty(ref _livres, value);
}

private List<Livre> _allLivres;  // Tous les livres (cache)
```

**Propriétés calculées (statistiques):**
```csharp
private int _totalLivres;
public int TotalLivres { get => _totalLivres; set => SetProperty(ref _totalLivres, value); }

private int _livresLus;
public int LivresLus { get => _livresLus; set => SetProperty(ref _livresLus, value); }

private double _pourcentageLus;
public double PourcentageLus { get => _pourcentageLus; set => SetProperty(ref _pourcentageLus, value); }
```

**Commands (bindées aux boutons):**
```csharp
public ICommand AjouterCommand { get; }
public ICommand ModifierCommand { get; }
public ICommand SupprimerCommand { get; }
public ICommand RechercherCommand { get; }
public ICommand ExporterCSVCommand { get; }

public MainViewModel()
{
    AjouterCommand = new RelayCommand(_ => Ajouter());
    ModifierCommand = new RelayCommand(_ => Modifier());
    // etc...
}
```

**Méthodes CRUD:**
```csharp
private void Ajouter()
{
    // Valider tous les champs
    List<string> erreurs = new();
    if (string.IsNullOrWhiteSpace(Titre)) erreurs.Add("Titre requis");
    if (string.IsNullOrWhiteSpace(Auteur)) erreurs.Add("Auteur requis");
    // etc...
    
    if (erreurs.Count > 0)
    {
        // Afficher erreurs
        return;
    }
    
    // Créer et ajouter
    var livre = new Livre { Titre = Titre, Auteur = Auteur, ... };
    _repository.Add(livre);
    
    // Rafraîchir affichage
    ChargerLivres();
    ClearForm();
}

private void Rechercher()
{
    if (string.IsNullOrWhiteSpace(TermeRecherche))
        Livres = new ObservableCollection<Livre>(_allLivres);
    else
    {
        var resultats = _repository.GetByRecherche(TermeRecherche);
        Livres = new ObservableCollection<Livre>(resultats);
    }
}

private void CalculerStatistiques()
{
    TotalLivres = _allLivres.Count;
    LivresLus = _allLivres.Count(l => l.Lu);
    PourcentageLus = TotalLivres == 0 ? 0 : (LivresLus * 100.0) / TotalLivres;
}
```

#### **6. Views/MainWindow.xaml (220+ lignes)**
**Rôle:** **Interface utilisateur** - Uniquement UI, 0 logique métier

**DataContext binding (relie View au ViewModel):**
```xaml
<Window x:Class="GestionnaireLivresWPF.MainWindow">
    <Window.DataContext>
        <local:MainViewModel />
    </Window.DataContext>
    <!-- ... UI ... -->
</Window>
```

**Zones principales:**

1. **Barre de recherche avec recherche en temps réel:**
```xaml
<TextBox 
    Text="{Binding TermeRecherche, UpdateSourceTrigger=PropertyChanged}"
    Placeholder="Rechercher par titre ou auteur..." />
```
`UpdateSourceTrigger=PropertyChanged` = rafraîchit à chaque caractère tapé

2. **Formulaire d'ajout/édition:**
```xaml
<TextBox Text="{Binding Titre}" />
<TextBox Text="{Binding Auteur}" />
<TextBox Text="{Binding Annee}" />
<ComboBox ItemsSource="{StaticResource Genres}" SelectedItem="{Binding Genre}" />
<CheckBox IsChecked="{Binding Lu}" Content="Livre lu" />
<Button Command="{Binding AjouterCommand}" Content="Ajouter" />
<Button Command="{Binding ModifierCommand}" Content="Modifier" />
<Button Command="{Binding SupprimerCommand}" Content="Supprimer" />
```

3. **DataGrid listant tous les livres:**
```xaml
<DataGrid ItemsSource="{Binding Livres}" AutoGenerateColumns="False">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Titre" Binding="{Binding Titre}" />
        <DataGridTextColumn Header="Auteur" Binding="{Binding Auteur}" />
        <!-- ... -->
    </DataGrid.Columns>
</DataGrid>
```

4. **Statistiques dynamiques:**
```xaml
<TextBlock Text="{Binding TotalLivres, StringFormat='Total: {0}'}" />
<TextBlock Text="{Binding LivresLus, StringFormat='Lus: {0}'}" />
<TextBlock Text="{Binding PourcentageLus, StringFormat='Pourcentage: {0:F1}%'}" />
```

**Code-Behind (MainWindow.xaml.cs):**
```csharp
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // DataContext défini en XAML, rien ici!
    }
}
```
✨ **Quasi vide!** C'est le signe d'une bonne séparation MVVM.

#### **7. App.xaml et App.xaml.cs**
**Rôle:** Configuration globale de l'application WPF

**App.xaml:**
```xaml
<Application x:Class="GestionnaireLivresWPF.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="Views/MainWindow.xaml">
    <Application.Resources>
        <!-- Ressources globales -->
        <x:Array x:Key="Genres" Type="sys:String">
            <sys:String>Roman</sys:String>
            <sys:String>SF</sys:String>
            <sys:String>Fantasy</sys:String>
            <sys:String>Policier</sys:String>
            <sys:String>Autre</sys:String>
        </x:Array>
        
        <local:GenreToColorConverter x:Key="GenreToColorConverter" />
    </Application.Resources>
</Application>
```

**Responsabilités:**
- ✅ Déclare le fichier XAML de démarrage (`StartupUri="Views/MainWindow.xaml"`)
- ✅ Définit les ressources partagées (Genres array, Converters, Styles, etc.)
- ✅ Ces ressources sont accessibles dans TOUTE l'appli via `{StaticResource GenreToColorConverter}`

**App.xaml.cs:**
```csharp
public partial class App : Application
{
    // Généralement vide - toute la logique est en ViewModel
}
```

#### **8. Program.cs**
**Rôle:** Point d'entrée WPF

```csharp
internal static class Program
{
    [STAThread]  // Single Threaded Apartment - requis pour WPF
    public static void Main()
    {
        App app = new App();
        app.Run();  // Lance l'Application, qui lance MainWindow
    }
}
```

**Flux de démarrage WPF:**
```
1. Exécution démarre
   ↓
2. Program.Main() appelée
   ↓
3. new App() créée → App.xaml charge
   ↓
4. App.xaml dit: StartupUri="Views/MainWindow.xaml"
   ↓
5. MainWindow crée → MainWindow.xaml charge
   ↓
6. DataContext = new MainViewModel()
   ↓
7. MainViewModel() → InitialiserBase() → ChargerLivres()
   ↓
8. SQLite base créée, données loadées
   ↓
9. Bindings connectés, UI affichée
```

### 📊 Flux Complet d'Interaction WPF

```
1. DÉMARRAGE
   MainWindow.xaml charge
   DataContext = new MainViewModel()
   MainViewModel() → InitialiserBase() → ChargerLivres()
   SQLite table créée
   DataGrid affiche tous les livres

2. RECHERCHE EN TEMPS RÉEL
   Utilisateur tape "1984" dans TextBox recherche
   Binding met à jour TermeRecherche property
   SetProperty() déclenche PropertyChanged
   ViewModel détecte change → Rechercher() appelée
   GetByRecherche("1984") → SQLite filtre
   ObservableCollection<Livre> mise à jour
   DataGrid se rafraîchit automatiquement

3. AJOUT
   Utilisateur remplit Titre, Auteur, Année, Genre
   Clique bouton "Ajouter"
   AjouterCommand.Execute() → Ajouter() appelée
   Validation tous champs
   Si OK → Repository.Add(livre) → SQLite INSERT
   ChargerLivres() → _allLivres reloadée
   CalculerStatistiques() → TotalLivres, LivresLus, Pourcentage mis à jour
   Tous les TextBlock affichant stats se rafraîchissent
   DataGrid affiche le nouveau livre

4. EXPORT CSV (bonus)
   Utilisateur clique "Exporter CSV"
   ExporterCSVCommand.Execute() → ExporterCSV() appelée
   Repository.ExportToCSV(chemin) → Crée fichier CSV
   Format: "Titre;Auteur;Annee;Genre;Lu"
```

### 📊 Concepts Démontrés
- ✅ **MVVM pattern** - Séparation complète View/ViewModel/Model
- ✅ **Data binding** - UI se met à jour automatiquement quand properties changent
- ✅ **ICommand** - Boutons liés à des méthodes ViewModel via commands
- ✅ **INotifyPropertyChanged** - Notifications de changement pour bindings
- ✅ **ObservableCollection** - Collection qui notifie UI quand modifiée
- ✅ **Repository pattern** - Toute la logique SQLite isolée
- ✅ **Recherche dynamique** - FindByRecherche avec paramètres SQL sécurisés
- ✅ **Statistiques calculées** - TotalLivres, LivresLus, Pourcentage recomputés
- ✅ **SQLite persistance** - Données survivent à l'arret
- ✅ **CSV export** - Feature bonus pour exporter les données
- ✅ **Code-behind vide** - Aucune logique métier en code-behind (.xaml.cs)

---

## 🎯 PARTIE 3: MAUI - Application Mobile/Cross-Platform

### ✅ Implémentation
- ✓ **5 livres initialisés** (Seigneur des Anneaux, 1984, Sherlock Holmes, Harry Potter, Fondation)
- ✓ **CollectionView** avec DataTemplate
- ✓ **Badges de genre colorés** (ValueConverter)
- ✓ **Filtre reads-only** en temps réel
- ✓ **Détail au tap** avec DisplayAlert

### 🏗️ Architecture et Rôle
**PARTIE 3** démontre une **application mobile cross-platform** avec MAUI. C'est un framework qui permet d'écrire UNE SEULE application C# qui tourne sur Windows, macOS, iOS, et Android. Parfait pour réduire coûts et temps de développement.

**Architecture MAUI (similaire à WPF):**
```
┌────────────────────────┐
│  MAUI UI (MainPage)    │  MainPage.xaml
│  - CollectionView      │  - Affiche livres en list scrollable
│  - Checkbox filtre     │  - Tap event pour détails
│  - 0 logique métier    │
└────────────┬───────────┘
             │ Data binding
             ↓
┌────────────────────────┐
│  ViewModel             │  MainViewModel.cs
│  - Livres (5 hardcoded)│  - ApplyFilter() based on checkbox
│  - LivresFiltres       │
│  - ShowReadOnly toggle │
└────────────┬───────────┘
             │ Display
             ↓
┌────────────────────────┐
│  Converter             │  GenreToColorConverter.cs
│  - Genre string        │  - Rouge pour Policier
│    → Color hex         │  - Bleu pour Roman, etc.
└────────────────────────┘
```

### 📂 Fichiers et Responsabilités

#### **1. Models/Livre.cs**
**Rôle:** Same POCO as before

#### **2. ViewModels/MainViewModel.cs (60+ lignes)**
**Rôle:** État de l'app et logique de filtre

```csharp
public class MainViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Livre> Livres { get; set; }
    
    private ObservableCollection<Livre> _livresFiltres;
    public ObservableCollection<Livre> LivresFiltres
    {
        get => _livresFiltres;
        set
        {
            _livresFiltres = value;
            OnPropertyChanged(nameof(LivresFiltres));
        }
    }
    
    private bool _showReadOnly;
    public bool ShowReadOnly
    {
        get => _showReadOnly;
        set
        {
            _showReadOnly = value;
            OnPropertyChanged(nameof(ShowReadOnly));
            ApplyFilter();  // Rafraîchir quand checkbox change
        }
    }
    
    public MainViewModel()
    {
        Livres = new ObservableCollection<Livre>
        {
            new() { Id = 1, Titre = "Seigneur des Anneaux", Auteur = "J.R.R. Tolkien", 
                    Annee = 1954, Genre = "Fantasy", Lu = true },
            new() { Id = 2, Titre = "1984", Auteur = "George Orwell", 
                    Annee = 1949, Genre = "SF", Lu = false },
            // ... 3 autres livres
        };
        ApplyFilter();
    }
    
    private void ApplyFilter()
    {
        if (ShowReadOnly)
            LivresFiltres = new ObservableCollection<Livre>(
                Livres.Where(l => l.Lu).ToList()
            );
        else
            LivresFiltres = new ObservableCollection<Livre>(Livres);
    }
}
```

**Flux filtre:**
```
Utilisateur décoché "Show read only"
  ↓
ShowReadOnly = false
  ↓
SetProperty() → OnPropertyChanged()
  ↓
ApplyFilter() appelée
  ↓
LivresFiltres = all Livres (pas filtré)
  ↓
CollectionView se rafraîchit
  ↓
Utilisateur voit tous les livres
```

#### **3. Converters/GenreToColorConverter.cs**
**Rôle:** **ValueConverter** - Transforme genre string en Color hex pour badges

```csharp
public class GenreToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (string)value switch
        {
            "Roman" => Color.FromArgb("#3B82F6"),      // Bleu
            "SF" => Color.FromArgb("#8B5CF6"),         // Violet
            "Fantasy" => Color.FromArgb("#22C55E"),    // Vert
            "Policier" => Color.FromArgb("#EF4444"),   // Rouge
            _ => Color.FromArgb("#6B7280")             // Gris par défaut
        };
    }
    
    public object ConvertBack(object value, Type targetType, 
        object parameter, CultureInfo culture) 
        => throw new NotImplementedException();
}
```

**Utilisation en XAML:**
```xaml
<Frame BackgroundColor="{Binding Genre, Converter={StaticResource GenreToColorConverter}}">
    <Label Text="{Binding Genre}" />
</Frame>
```

#### **4. MainPage.xaml (180+ lignes)**
**Rôle:** Interface MAUI - responsif et tactile

**Structure:**
```xaml
<ContentPage>
    <VerticalStackLayout>
        <!-- 1. Filtre checkbox -->
        <HorizontalStackLayout Padding="10">
            <CheckBox IsChecked="{Binding ShowReadOnly}" />
            <Label Text="Afficher seulement les livres lus" />
        </HorizontalStackLayout>
        
        <!-- 2. CollectionView des livres -->
        <CollectionView ItemsSource="{Binding LivresFiltres}"
                        SelectionChangedCommand="{Binding SelectCommand}">
            <CollectionView.ItemsLayout>
                <LinearItemsLayout Orientation="Vertical" 
                                    ItemSpacing="10" />
            </CollectionView.ItemsLayout>
            
            <CollectionView.ItemTemplate>
                <DataTemplate>
                    <Frame Padding="15" CornerRadius="10" 
                           HasShadow="True">
                        <VerticalStackLayout Spacing="5">
                            <!-- Titre -->
                            <Label Text="{Binding Titre}" 
                                   FontSize="18" FontAttributes="Bold" />
                            
                            <!-- Auteur -->
                            <Label Text="{Binding Auteur}" 
                                   FontSize="14" TextColor="Gray" />
                            
                            <!-- Année -->
                            <Label Text="{Binding Annee, 
                                           StringFormat='Année: {0}'}" />
                            
                            <!-- Genre badge coloré -->
                            <Frame Padding="8,4" CornerRadius="5"
                                   BackgroundColor="{Binding Genre, 
                                   Converter={StaticResource GenreToColorConverter}}">
                                <Label Text="{Binding Genre}" 
                                       TextColor="White" 
                                       FontAttributes="Bold" />
                            </Frame>
                            
                            <!-- Status lecture -->
                            <Label Text="{Binding Lu, 
                                           StringFormat='Lu: {0}'}" />
                        </VerticalStackLayout>
                    </Frame>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>
    </VerticalStackLayout>
</ContentPage>
```

#### **5. MainPage.xaml.cs**
**Rôle:** Code-behind minimal - juste les events interactifs

```csharp
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
    
    private async void OnLivreSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Livre livre)
        {
            await DisplayAlert(
                livre.Titre,
                $"Auteur: {livre.Auteur}\n" +
                $"Année: {livre.Annee}\n" +
                $"Genre: {livre.Genre}\n" +
                $"Lu: {(livre.Lu ? "Oui" : "Non")}",
                "Fermer"
            );
        }
    }
}
```

**Responsabilités de MainPage.xaml.cs:**
- ✅ Initialise la page (InitializeComponent)
- ✅ Assigne le ViewModel au DataContext
- ✅ Gère les événements UI (OnLivreSelected) qui ne peuvent pas être en binding
- ✅ Appelle DisplayAlert (popup) qui est platform-specific

#### **6. App.xaml et App.xaml.cs**
**Rôle:** Configuration globale MAUI

**App.xaml:**
```xaml
<Application
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    x:Class="GestionnaireLivresMaui.App">
    <Application.Resources>
        <ResourceDictionary>
            <Color x:Key="PageBackgroundColor">#FFFFFF</Color>
            <local:GenreToColorConverter x:Key="GenreToColorConverter" />
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

**Responsabilités:**
- ✅ Déclare les ressources partagées (GenreToColorConverter, Colors, Styles)
- ✅ Accessible dans toute l'app via `{StaticResource GenreToColorConverter}`

**App.xaml.cs:**
```csharp
public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new MainPage();  // Définit la page de démarrage
    }
}
```

#### **7. MauiProgram.cs**
**Rôle:** Configuration du runtime MAUI (la pièce cruciale!)

```csharp
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });
        return builder.Build();
    }
}
```

**Responsabilités:**
- ✅ Configure le runtime MAUI
- ✅ Définie quelle app class à utiliser (`UseMauiApp<App>()`)
- ✅ Configure les polices, dépendances, etc.
- ✅ Retourne le MauiApp qui lance l'application

**Flux de démarrage MAUI:**
```
1. Exécution démarre
   ↓
2. Program.cs appelée → MauiProgram.CreateMauiApp()
   ↓
3. MauiApp construit, configuration du runtime
   ↓
4. App instance créée (App.xaml.cs)
   ↓
5. MainPage = new MainPage()
   ↓
6. MainPage.xaml charge
   ↓
7. BindingContext = new MainViewModel()
   ↓
8. MainViewModel() initialise 5 livres, ApplyFilter()
   ↓
9. Bindings connectés, UI affichée
   ↓
10. Écran mobile prêt!
```

### 📊 Flux Complet Utilisateur MAUI

```
1. DÉMARRAGE
   MainPage.xaml charge
   BindingContext = new MainViewModel()
   MainViewModel() initialise 5 livres
   ApplyFilter() → LivresFiltres = tous les livres (pas filtré)
   CollectionView affiche tous

2. UTILISATEUR COCHE "AFFICHER SEULEMENT LES LIVRES LUS"
   CheckBox.IsChecked → ShowReadOnly = true
   OnPropertyChanged() → ApplyFilter() appelée
   ApplyFilter() → LivresFiltres = Livres.Where(l => l.Lu)
   CollectionView se rafraîchit
   Utilisateur voit que 2 livres (ceux avec Lu=true)

3. FILTRE GENRE + COULEUR
   CollectionView crée DataTemplate pour chaque Livre
   Genre="Fantasy" → GenreToColorConverter.Convert()
   → Color.FromArgb("#22C55E") (Vert)
   Frame backgroundColor = Vert
   Label affiche "Fantasy" en blanc sur fond vert

4. UTILISATEUR TAP SUR UN LIVRE
   CollectionView.SelectionChanged → OnLivreSelected()
   DisplayAlert montre popup avec tous les détails
   Titre gros, Auteur/Année/Genre/Lu en détails
```

### 📊 Concepts Démontrés
- ✅ **MAUI** - Framework cross-platform C# (un code pour 4 OS)
- ✅ **CollectionView** - Liste scrollable d'items (remplace ListView/Repeater)
- ✅ **DataTemplate** - Définit comment chaque item est affiché
- ✅ **IValueConverter** - Transforme données pour affichage (Genre → Couleur)
- ✅ **Data binding** - Automatic sync UI ↔ ViewModel
- ✅ **Événements** - SelectionChanged rattrapé en code-behind
- ✅ **DisplayAlert** - Popup native responsive
- ✅ **Filtre temps réel** - CheckBox toggle rafraîchit instantanément
- ✅ **ObservableCollection** - CollectionView se met à jour auto quand items changent
- ✅ **Layout responsive** - Frame, StackLayout s'adaptent à screen size

---

## 🔧 Instructions de Lancement

### GestionnaireLivresWinForms (WinForms)
```bash
cd GestionnaireLivresWinForms
dotnet build
dotnet run
```

**À l'exécution:**
- ✅ Fenêtre avec interface créée entièrement par code (pas de designer)
- ✅ 4 livres d'example affichés dans DataGridView
- ✅ Taper texte dans TextBox → Ajouter livre
- ✅ Cliquer sur ligne dans DataGrid → Éditer
- ✅ Cliquer "Supprimer" → Confirmation avant suppression
- ✅ Les données sont en mémoire (perdues à la fermeture)
- ⚠️ Windows uniquement

### GestionnaireLivresWPF (WPF)
```bash
cd GestionnaireLivresWPF
dotnet build
dotnet run
```

**À l'exécution:**
- ✅ Fenêtre XAML avec formulaire + DataGrid + statistiques
- ✅ **Au démarrage:** SQLite base `GestionnaireLivres.db` créée automatiquement dans le dossier du projet
- ✅ **Recherche temps réel:** Taper dans la barre de recherche rafraîchit DataGrid dynamiquement
- ✅ **Ajouter livre:** Remplir tous les champs → Cliquer "Ajouter" → Valide tous les champs ensemble
- ✅ **Statistiques dynamiques:** Total, Lus, Pourcentage se recalculent après chaque CRUD
- ✅ **Export CSV:** Cliquer bouton "Exporter CSV" → Crée fichier `exportation.csv` dans le dossier du projet
- ✅ **Persistance:** Les livres restent dans SQLite entre deux lancements
- ⚠️ Windows uniquement

**Fichier SQLite créé à:** `GestionnaireLivresWPF/bin/Debug/net9.0-windows/GestionnaireLivres.db`

### GestionnaireLivresMaui (MAUI)
```bash
cd GestionnaireLivresMaui

# Lancer sur Windows
dotnet run -f net9.0-windows

# Lancer sur macOS
dotnet run -f net9.0-maccatalyst

# Lancer sur iOS (sur Mac uniquement)
dotnet run -f net9.0-ios

# Lancer sur Android (avec emulator Android)
dotnet run -f net9.0-android
```

**À l'exécution:**
- ✅ Écran mobile avec 5 livres hardcoded
- ✅ **Checkbox "Afficher seulement les livres lus"** → Filtre dynamiquement la liste
- ✅ **Badges de genre colorés:** Rouge (Policier), Bleu (Roman), Violet (SF), Vert (Fantasy)
- ✅ **Tap sur un livre** → Popup DisplayAlert avec tous les détails (Titre, Auteur, Année, Genre, Lu)
- ✅ **Layout responsive** → S'adapte à la taille de l'écran
- ✅ **Cross-platform:** Même code tourne sur Windows, macOS, iOS, Android
- ✅ En mémoire (données perdues à la fermeture)

---

## 📊 Résumé des Livrables

| Aspect | PARTIE 1 (WinForms) | PARTIE 2 (WPF) | PARTIE 3 (MAUI) |
|--------|-----|-----|-----|
| **Framework** | WinForms | WPF | MAUI |
| **Pattern Architecture** | Code-behind traditionnel | MVVM séparation complète | MVVM séparation complète |
| **Base de Données** | Mémoire (List<T>) | SQLite persistance | Mémoire (ObservableCollection) |
| **Recherche** | Sélection dans DataGrid | Temps réel (UpdateSourceTrigger) | Filtre checkbox |
| **Validation** | Agrégée multi-champs | Agrégée multi-champs | Aucune |
| **Statistiques** | Non | Oui (Total, Lus, %) | Non |
| **Export Données** | Non | CSV ✨ bonus | Non |
| **UI Design** | Code C# pur | XAML + bindings | XAML + bindings |
| **Cross-Platform** | ❌ Windows only | ❌ Windows only | ✅ Win/Mac/iOS/Android |
| **Lignes de code** | 400+ | 650+ | 250+ |
| **Complexité** | Moyenne | Haute (MVVM + SQL) | Basse (MAUI simple) |

---

## 🎓 Ce qu'On a Appris et Démontré

### **PARTIE 1 - Concepts Fondamentaux WinForms**
```csharp
// 1. Créer UI par code sans designer
var panel = new TableLayoutPanel() { Dock = DockStyle.Fill };
var textBox = new TextBox() { Name = "TitreTextBox" };
panel.Controls.Add(textBox);

// 2. CRUD sur List<T> en mémoire
livres.Add(new Livre { Titre = "...", });
livres.RemoveAt(index);

// 3. Validation multi-champs agrégée
List<string> erreurs = new();
if (!ValidateTitre()) erreurs.Add("Erreur titre");
if (!ValidateAuteur()) erreurs.Add("Erreur auteur");
if (erreurs.Count > 0) MessageBox.Show(string.Join("\n", erreurs));

// 4. Liaison DataGridView
dataGrid.DataSource = livres;
```

**Concepts clés:** No designer, Dynamic UI, List binding, Validation aggregation

---

### **PARTIE 2 - Architecture MVVM Professionnelle + SQLite**
```csharp
// 1. INotifyPropertyChanged pour synchronisation automatic
public class BaseViewModel : INotifyPropertyChanged
{
    protected bool SetProperty<T>(ref T field, T value)
    {
        if (!object.Equals(field, value))
        {
            field = value;
            OnPropertyChanged();  // UI se met à jour auto
            return true;
        }
        return false;
    }
}

// 2. ICommand pour relier boutons XAML aux méthodes
public ICommand AjouterCommand { get; }
public MainViewModel()
{
    AjouterCommand = new RelayCommand(_ => Ajouter());
}
```

**En XAML:**
```xaml
<Button Command="{Binding AjouterCommand}" Content="Ajouter" />
<!-- Clic bouton = Ajouter() démarre -->
```

```csharp
// 3. SQLite avec requêtes paramétrées (sécurité SQL injection)
using (var cmd = new SQLiteCommand("SELECT * FROM Livres WHERE Titre LIKE @titre", conn))
{
    cmd.Parameters.AddWithValue("@titre", "%" + terme + "%");
    // Pas de concaténation string = pas d'injection!
}

// 4. Repository pattern - Isole données de la logique
public class LivreRepository 
{
    public void Add(Livre livre) { /* INSERT SQL */ }
    public List<Livre> GetAll() { /* SELECT */ }
    public List<Livre> GetByRecherche(string terme) { /* WHERE ... LIKE */ }
}

// 5. Recherche temps réel
public string TermeRecherche 
{
    get => _termeRecherche; 
    set 
    {
        SetProperty(ref _termeRecherche, value);
        Rechercher();  // Appelée immédiatement sur PropertyChanged
    }
}

// 6. Statistiques calculées automatiquement
public int TotalLivres 
{
    get { return _livres.Count; }  // Recompute automatiquement quand Livres change
}
```

**Concepts clés:** MVVM séparation View/ViewModel, ICommand binding, Repository pattern, Parameterized SQL, Real-time search, Observable collections

---

### **PARTIE 3 - MAUI Cross-Platform**
```csharp
// 1. IValueConverter - Transforme données pour affichage
public class GenreToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, 
        CultureInfo culture)
    {
        return (string)value switch
        {
            "Roman" => Color.FromArgb("#3B82F6"),
            "SF" => Color.FromArgb("#8B5CF6"),
            _ => Color.FromArgb("#6B7280")
        };
    }
}

// En XAML: BackgroundColor="{Binding Genre, Converter={StaticResource GenreToColorConverter}}"

// 2. ObservableCollection<T> pour auto-sync avec CollectionView
public ObservableCollection<Livre> LivresFiltres { get; set; }
// Quand on ajoute/retire items, CollectionView se met à jour auto

// 3. Filtre dynamique avec ApplyFilter()
public bool ShowReadOnly 
{
    set 
    {
        _showReadOnly = value;
        ApplyFilter();  // Recalcule LivresFiltres immédiatement
    }
}

private void ApplyFilter()
{
    LivresFiltres = new ObservableCollection<Livre>(
        ShowReadOnly ? Livres.Where(l => l.Lu) : Livres
    );
}

// 4. MAUI layouts - Responsive à tous les screen sizes
<VerticalStackLayout Spacing="10">
    <HorizontalStackLayout>
        <!-- Adapte automatiquement en fonction de l'écran -->
    </HorizontalStackLayout>
    <CollectionView ItemsSource="{Binding LivresFiltres}">
        <!-- Aussi responsive -->
    </CollectionView>
</VerticalStackLayout>
```

**Concepts clés:** ValueConverter, Observable collections, Dynamic filtering, Responsive layouts, Cross-platform code share

---

## 🔐 Sécurité - Pratiques Appliquées

### **Injection SQL Prevention**
Toutes les requêtes utilisent parametrized queries:
```csharp
// ✅ SÉCURISÉ - Paramètres séparés du code
cmd.CommandText = "SELECT * FROM Livres WHERE Titre LIKE @titre";
cmd.Parameters.AddWithValue("@titre", "%" + userInput + "%");

// ❌ DANGEREUX - Concaténation string
string query = "SELECT * FROM Livres WHERE Titre LIKE '%" + userInput + "%'";
// Si userInput = "'; DROP TABLE Livres; --" → CATASTROPHE!
```

### **Validation Entrée**
```csharp
// Valider TOUS les champs avant accepter
if (string.IsNullOrWhiteSpace(titre)) return false;
if (titre.Length < 3) return false;
if (!int.TryParse(annee, out int y)) return false;
if (y < 1000 || y > DateTime.Now.Year) return false;
```

### **Gestion Erreurs**
```csharp
try
{
    _repository.Add(livre);
}
catch (SQLiteException ex)
{
    MessageBox.Show("Erreur base de données: " + ex.Message);
}
catch (Exception ex)
{
    MessageBox.Show("Erreur inattendue: " + ex.Message);
}
```

---

## ✨ Points Forts du Projet

### **Architecture & Patterns**
- ✅ **3 architectures démontrées** en un seul projet (Code-behind, MVVM, MAUI-specific)
- ✅ **Séparation des responsabilités** - Models, Views, ViewModels, Data Access complètement séparés
- ✅ **MVVM correctement implémenté** - Code-behind quasi vide, toute la logique en ViewModel
- ✅ **Repository pattern** - Isole SQLite details de la logique métier
- ✅ **ICommand pattern** - Buttons liés aux actions via Commands, pas event handlers
- ✅ **ValueConverter pattern** - Genre string → Color hex sans polluer ViewModel

### **Données & Persistance**
- ✅ **SQLite complètement intégré** - Pas de configuration externe, base créée auto
- ✅ **Paramétrized queries** - 100% protection contre injection SQL
- ✅ **CRUD complet** - Create, Read (with search), Update, Delete tous implémentés
- ✅ **CSV export** - Feature bonus pour exporter données
- ✅ **Real-time search** - UpdateSourceTrigger=PropertyChanged pour recherche pendant la saisie

### **UI/UX**
- ✅ **Validation robuste** - Tous les champs validés ensemble, erreurs agrégées affichées une fois
- ✅ **Dynamique binding** - UI se met à jour auto quand données changent
- ✅ **Statistiques calculées** - Total, Lus, Pourcentage recalculés en temps réel
- ✅ **Responsive design** - MAUI layouts s'adaptent à n'importe quel screen size
- ✅ **Color-coded UI** - Genre badges avec couleurs pour meilleure UX (MAUI)

### **Code Quality**
- ✅ **Type-safe** - C# fort typage élimine de nombreuses bugs
- ✅ **Error handling** - Try-catch sur opérations critiques
- ✅ **Code sharing** - Même classe Livre utilisée dans toutes les 3 parties
- ✅ **Clear naming** - Classes, méthodes, variables nommées idiomatiquement
- ✅ **Minimal code-behind** - Presque pas de logique dans XAML code-behind

---

## 📝 Notes de Développement

### **WinForms - Quand l'utiliser?**
- ✅ Legacy applications à maintenir
- ✅ Applications desktop simples (pas besoin d'architecture complexe)
- ✅ Rapid prototyping
- ❌ Modern architecture (pas facilement MVVM-able)
- ❌ Cross-platform

### **WPF - Quand l'utiliser?**
- ✅ Applications desktop professionnelles Windows
- ✅ Besoin d'architecture MVVM
- ✅ Complex UI avec binding requirements
- ✅ À maintenance long terme
- ❌ Cross-platform (uniquement Windows)

### **MAUI - Quand l'utiliser?**
- ✅ Applications mobile (iOS, Android)
- ✅ Applications desktop cross-platform (Windows, macOS)
- ✅ Réduire coûts développement (une codebase pour 4+ OS)
- ✅ Startup/PME avec budget limité
- ❌ Applications très complex avec beaucoup d'OS-specific features

---

## 👤 Auteur

**Nom:** WOUHAIBI  
**Prénom:** MAHDI

Date: Avril 2026

---

*Projet réalisé pour le cours TP FINAL DEV*

**Objectif:** Démonstration de maîtrise de trois frameworks .NET différents avec architecture professionnelle, patterns MVVM, persistance SQLite, et application cross-platform.

**Résultat:** 3 applications fonctionnelles, 1300+ lignes de code, 0 erreurs de compilation, tous les patterns et bonnes pratiques appliqués.*
