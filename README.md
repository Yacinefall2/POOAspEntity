# POOAspEntity – Yacine Fall

Solution du TP ASP.NET Core / Entity Framework Core et .NET MAUI.

## P5AspEntity

API minimale PizzaStore du module [Microsoft Learn](https://learn.microsoft.com/fr-fr/training/modules/build-web-api-minimal-database/). Modèle Pizza, contexte EF Core, base SQLite persistante et opérations CRUD. La migration InitialCreate est livrée et appliquée au démarrage.

Prérequis : SDK .NET 8 (ou plus récent).

```powershell
dotnet run --project P5AspEntity
```

Swagger : http://localhost:5100/swagger en mode développement. Routes : GET /pizzas, GET /pizza/{id}, POST /pizza, PUT /pizza/{id}, DELETE /pizza/{id}.

Pour utiliser les outils EF : `dotnet tool restore`, puis `dotnet ef database update --project P5AspEntity`.

## P8Maui

Projet .NET MAUI complet, avec les points du [parcours Microsoft Learn](https://learn.microsoft.com/fr-fr/training/paths/build-apps-with-dotnet-maui/) :

- Phoneword : conversion d’un numéro en lettres et utilisation de PhoneDialer ;
- Notes : interface XAML, Editor adapté à la plateforme, sauvegarde locale, liaisons et commandes d’un ViewModel ;
- Pourboire : Grid, StackLayout et liaison entre Slider et Label ;
- styles partagés dans App.xaml et ressource dynamique de couleur ;
- navigation Shell par menu et onglets ;
- Contacts : stockage SQLite et accès asynchrones.

Prérequis : SDK .NET 10 et charge de travail MAUI correspondant à la plateforme.

Sur Windows :

```powershell
dotnet workload install maui-windows
dotnet build P8Maui/P8Maui.csproj -p:TargetFrameworks=net10.0-windows10.0.19041.0
dotnet run --project P8Maui/P8Maui.csproj -p:TargetFrameworks=net10.0-windows10.0.19041.0 -f net10.0-windows10.0.19041.0
```

Pour Android, installer la charge `maui-android`, puis choisir `net10.0-android` et un appareil ou émulateur. iOS et Mac Catalyst nécessitent un Mac et les outils Apple.

## Vérification

Compilation de P5AspEntity et de P8Maui pour Windows effectuée. L’exécution locale de l’API est bloquée par la stratégie de contrôle d’applications Windows de cet ordinateur. Les autres plateformes n’ont pas été exécutées ici.
