# 🎁 Bonus: Code Gap Fill - RelayCommand

## Question: Complétez la classe RelayCommand

Le RelayCommand est une implémentation du pattern Command pour les événements WPF. Voici le code original avec les trous à remplir:

```csharp
public class RelayCommand : ___
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;
    
    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(___));
        _canExecute = canExecute;
    }
    
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? ___;
    
    public void Execute(object? parameter) => _execute(parameter);
    
    public event EventHandler? ___;
}
```

---

## ✅ Réponses

### 1️⃣ Premier trou: `public class RelayCommand : ___`

**Réponse:** `ICommand`

**Explication:**
- Le RelayCommand doit implémenter l'interface `ICommand`
- Cette interface est définie dans `System.Windows.Input`
- Elle requiert l'implémentation de:
  - `CanExecute(object? parameter)` - méthode
  - `Execute(object? parameter)` - méthode
  - `CanExecuteChanged` - événement

**Code:**
```csharp
public class RelayCommand : ICommand
```

---

### 2️⃣ Deuxième trou: `throw new ArgumentNullException(nameof(___));`

**Réponse:** `execute`

**Explication:**
- Le paramètre `execute` est l'action à exécuter
- Il ne doit jamais être null (car c'est le cœur du command)
- On lance une `ArgumentNullException` si quelqu'un passe null
- Le `nameof(execute)` donnera le nom du paramètre dans le message d'erreur

**Code:**
```csharp
_execute = execute ?? throw new ArgumentNullException(nameof(execute));
```

---

### 3️⃣ Troisième trou: `public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? ___;`

**Réponse:** `true`

**Explication:**
- `CanExecute` retourne un boolean
- Si `_canExecute` est null (pas de condition), on retourne `true` (command toujours exécutable)
- L'opérateur `??` (coalescence nulle) gère le cas null
- Logique:
  - Si `_canExecute` existe → appeler la fonction
  - Sinon → retourner `true` (exécutable par défaut)

**Code:**
```csharp
public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
```

---

### 4️⃣ Quatrième trou: `public event EventHandler? ___`;

**Réponse:** `CanExecuteChanged`

**Explication:**
- L'événement `CanExecuteChanged` est requis par l'interface `ICommand`
- Il notifie quand l'état "peut exécuter" change
- Permet au bouton de se réactiver/désactiver automatiquement
- Le `EventHandler?` est le type d'événement standard pour les événements simples

**Code:**
```csharp
public event EventHandler? CanExecuteChanged;
```

**Note implémentation complet:**
```csharp
public event EventHandler? CanExecuteChanged
{
    add { CommandManager.RequerySuggested += value; }
    remove { CommandManager.RequerySuggested -= value; }
}
```

Cela lie `CanExecuteChanged` à `CommandManager.RequerySuggested` de WPF, ce qui déclenche automatiquement une vérification de l'état CanExecute.

---

## 📝 Réponses Complètes (Résumé)

| Trou | Réponse | Raison |
|------|---------|--------|
| 1 | `ICommand` | Interface requise pour les commands WPF |
| 2 | `execute` | Paramètre qui ne doit pas être null |
| 3 | `true` | Valeur par défaut si pas de condition |
| 4 | `CanExecuteChanged` | Événement requis par ICommand |

---

## 🔍 Code Complet Correct

```csharp
using System;
using System.Windows.Input;

namespace GestionnaireLivresWPF.ViewModels
{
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
}
```

---

## 📚 Ressources

- [ICommand Interface MSDN](https://docs.microsoft.com/en-us/dotnet/api/system.windows.input.icommand)
- [CommandManager Class MSDN](https://docs.microsoft.com/en-us/dotnet/api/system.windows.input.commandmanager)
- [RelayCommand Pattern](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview)

---

**✅ Bonus implémenté dans:** [ViewModels/RelayCommand.cs](GestionnaireLivresWPF/ViewModels/RelayCommand.cs)
