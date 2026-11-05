# SAE-2.1-2.2

Jeu de Puissance 4 avec backend C#, interface WPF et projets de tests.

## Prérequis et démarrage

Les projets ciblent `net10.0-windows` et utilisent WPF : prévoir Windows et le SDK .NET 10. Depuis la racine :

```powershell
dotnet run --project InterfacePuissance4/InterfacePuissance4.csproj
```

## Tests

```powershell
dotnet test TestsPuissance4/TestsPuissance4.csproj
dotnet test TestJoueurIA/TestJoueurIA.csproj
```

Compilation, exécution WPF et tests non exécutés lors de cette vérification documentaire (environnement Linux).

## Contribution

Merci de crée des branches secondaires pour coder (feature/nouveauté) et de push uniquement quand il n'y a plus de bug et que tout est vérifier.
