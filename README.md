# POOAspEntity – Yacine Fall

TP .NET Entity Framework Core et ASP.NET Core / .NET MAUI – ESP / UCAD, GLSI 2026-2027 (E. H. Ousmane Diallo).

## P5AspEntity – ASP.NET Core, Entity Framework Core et base de données

API minimale **PizzaStore** (module Microsoft Learn « Utiliser une base de données avec une API minimale, Entity Framework Core et ASP.NET Core ») :

- modèle `Pizza` et contexte `PizzaDb` (Entity Framework Core) ;
- base **SQLite** persistante (`Pizzas.db`) ;
- routes CRUD : `GET /pizzas`, `GET /pizza/{id}`, `POST /pizza`, `PUT /pizza/{id}`, `DELETE /pizza/{id}` ;
- documentation et tests avec **Swagger**.

```
cd P5AspEntity
dotnet tool install --global dotnet-ef --version 8.0.*
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Puis ouvrir `http://localhost:5100/swagger`.

## P8Maui – Application mobile .NET MAUI

Application **Phoneword** (module Microsoft Learn « Créer une application multiplateforme avec .NET MAUI ») : saisie d'un numéro en lettres, conversion en chiffres (`PhonewordTranslator`) et appel via `PhoneDialer`.

Fichiers à placer dans un projet créé avec `dotnet new maui -n P8Maui` : `MainPage.xaml`, `MainPage.xaml.cs`, `PhonewordTranslator.cs`.
