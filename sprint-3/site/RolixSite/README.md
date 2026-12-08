# ROLIX : site client (ASP.NET Core 8 + Dataverse)

Site vitrine et service client de ROLIX, branché directement sur le Dataverse du POC
(environnement `BUT_INFO_SAE_DYYNAMICS_ROLIX`). Il remplace le site Power Pages.

Aucun package NuGet : l'application appelle l'API Web Dataverse avec `HttpClient`
et récupère son jeton Entra ID par le flux « client credentials ».

## Pages et user stories

| Page | URL | Données Dataverse | US |
|---|---|---|---|
| Accueil | `/` | collections + une montre par collection | – |
| Catalogue | `/Montres` (filtre `?collection=`) | `product` actifs avec mouvement renseigné, `rlx_collection` | US-01 |
| Fiche montre | `/montres/{id}` | prix + caractéristiques (`rlx_mouvement`, `rlx_materiau`, `rlx_diametre`, `rlx_etancheite`, `rlx_reservemarche`) | US-01 |
| Demande de devis | `/Devis` | crée un **prospect** (`lead`) : origine Web, `rlx_ProduitSouhaite` | US-02 |
| Service après-vente | `/Service` | retrouve ou crée le **contact** (par e-mail), crée l'**incident** : type, origine Web, prise en charge « À valider », montre, n° de série, date d'achat, boutique | US-07 |
| Suivre ma demande | `/Service/Suivi` | lit l'incident par n° + e-mail du client : décision qualité et étape de réparation | US-15 / US-30 côté client |
| Boutiques | `/Boutiques` | table `site` (Boutique Geneviève, Boutique Lausagne) | – |

Les demandes créées par le site arrivent dans les vues déjà en place dans le CRM
(« Demandes de devis web », « SAV - Demandes à valider ») et déclenchent le flux
« ROLIX - SAV : décision de prise en charge ».

## 1. Lancer le site (mode démonstration)

Prérequis : SDK .NET 8 (inclus dans Visual Studio 2022) ou `dotnet` en ligne de commande.

```bash
cd RolixSite
dotnet run
```

Ouvrez l'URL affichée (ex. http://localhost:5xxx). Tant que `ClientId` / `ClientSecret`
sont vides, un bandeau indique le **mode démonstration** : catalogue copié du CRM,
demandes gardées en mémoire. Numéro de suivi de démo : `CAS-DEMO-0001` + `demo@rolix.ch`.

Dans Visual Studio : ouvrez `RolixSite.csproj`, puis F5.

## 2. Connecter le site à Dataverse

### Méthode simple (développement) : connexion par code — testée et utilisée
Double-cliquez sur **Lancer-RolixSite.cmd**. En environnement Development, le site demande un code
de connexion (`"UseDeviceLogin": true` dans appsettings.Development.json) :
la console affiche « ouvrez https://login.microsoft.com/device et saisissez le code XXXXXXXXX ».
Connectez-vous avec votre compte Dynamics : le site lit et écrit alors dans le CRM **avec vos droits**.
Aucune inscription d'application ni secret : c'est la méthode à utiliser avec un compte étudiant,
car l'annuaire de l'université interdit la création d'inscriptions d'application.
Le code est à refaire à chaque redémarrage du site.

### Méthode production : inscription d'application (compte administrateur Entra ID requis)

### a. Inscrire l'application dans Entra ID
1. https://portal.azure.com → **Microsoft Entra ID** → **Inscriptions d'applications** → **Nouvelle inscription**.
2. Nom : `ROLIX Site web`, comptes de cet annuaire uniquement → **S'inscrire**.
3. Notez l'**ID d'application (client)**. L'ID de l'annuaire (tenant) est déjà dans `appsettings.json`.
4. **Certificats et secrets** → **Nouveau secret client** → copiez la **valeur** (elle ne sera plus affichée).

Aucune autorisation d'API n'est à ajouter : l'accès se règle dans Dataverse.

### b. Créer l'utilisateur d'application dans Dataverse
1. https://admin.powerplatform.microsoft.com → **Environnements** → `BUT_INFO_SAE_DYYNAMICS_ROLIX`
   → **Paramètres** → **Utilisateurs + autorisations** → **Utilisateurs d'application**.
2. **Nouvel utilisateur d'application** → choisissez l'application `ROLIX Site web`,
   l'unité commerciale racine, et le rôle **ROLIX - Site web** (déjà créé dans la solution POC ROLIX).

Ce rôle donne uniquement : lecture des produits, collections, boutiques et contacts ;
création de contacts, prospects, incidents et notes.

### c. Renseigner le secret (sans le mettre dans le code)
```bash
cd RolixSite
dotnet user-secrets set "Dataverse:ClientId" "<ID d'application>"
dotnet user-secrets set "Dataverse:ClientSecret" "<valeur du secret>"
dotnet run
```
Le bandeau « mode démonstration » disparaît : les données viennent du CRM.
En production (Azure App Service…), utilisez les variables d'environnement
`Dataverse__ClientId` et `Dataverse__ClientSecret`.

Pour revenir aux données de démo sans toucher au secret : `"DemoMode": true`.

## 3. Ce qu'il faut tester une fois connecté
1. `/Montres` : les 8 montres du CRM ; modifiez un prix dans le CRM, il apparaît sous 5 minutes (cache).
2. `/Devis` : envoyez une demande → CRM, **Prospects** → vue **Demandes de devis web**.
3. `/Service` : envoyez un retour sous garantie → numéro affiché → CRM, app **ROLIX Atelier SAV** → **SAV - Demandes à valider**.
4. Dans le CRM, acceptez la demande et changez l'étape → `/Service/Suivi` avec le numéro et l'e-mail : la frise suit.

## Structure
```
Controllers/   Home, Montres, Devis, Service (SAV + suivi), Boutiques
Services/      DataverseClient (jeton + API Web), DataverseRepository, DemoRepository, Cadran (SVG)
Models/        Montre, Collection, Boutique, formulaires, valeurs des choix Dataverse
Views/         Razor ; wwwroot/css/site.css ; wwwroot/js/site.js (cadrans à l'heure de Genève)
```

Les cadrans sont dessinés en SVG à partir du matériau du boîtier : pas besoin de photos.
Pour ajouter une vraie photo plus tard, ajoutez une colonne image sur `product` et
remplacez l'appel `Cadran.Svg(...)` dans `_CarteMontre.cshtml` et `Montres/Detail.cshtml`.
