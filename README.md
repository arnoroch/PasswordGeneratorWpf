# Générateur de mots de passe WPF

Application WPF .NET 10 hors ligne permettant de générer des mots de passe cryptographiquement sûrs, personnalisables et copiables en un clic.

## Fonctionnalités

- Génération avec `System.Security.Cryptography.RandomNumberGenerator`, sans `System.Random`.
- Choix des chiffres, minuscules, majuscules et caractères spéciaux.
- Exclusion des caractères similaires `0`, `O`, `I`, `1` et `l`.
- Longueur de 6 à 64 caractères (15 par défaut) et quantité de 1 à 20 (5 par défaut).
- Au moins un caractère de chaque catégorie active, puis mélange de Fisher-Yates.
- Copie d’un mot de passe en cliquant dessus et effacement des résultats.
- Fonctionnement 100 % hors ligne, sans stockage persistant des mots de passe.

## Prérequis

- Windows.
- .NET 10 Desktop Runtime pour exécuter l'application, ou SDK .NET 10 pour la développer.

## Compilation et exécution

```bash
dotnet restore
dotnet build
dotnet run
```

Vous pouvez également ouvrir `PasswordGeneratorWpf.csproj` dans Visual Studio.

## Structure du projet

```text
PasswordGeneratorWpf/
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── Models/PasswordOptions.cs
├── Services/PasswordGeneratorService.cs
└── PasswordGeneratorWpf.csproj
```
