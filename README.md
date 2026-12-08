# ROLIX – CRM Dynamics 365 et site client

Projet de SAÉ du BUT Informatique d'Etienne Masson-Gautier. ROLIX est une manufacture horlogère fictive de Genève, avec deux boutiques (Genève et Lausanne). Le projet livre :

- un **CRM sur Dynamics 365 / Dataverse** pour les commerciaux, l'atelier, l'équipe qualité et la direction ;
- un **site client en ASP.NET Core (C#)** qui lit et écrit dans le même Dataverse : catalogue, comptes clients, demandes de devis, demandes SAV et suivi des réparations.

Site en ligne : **https://rolix-site-emasson.azurewebsites.net**

## Organisation du dépôt

```
site-web/RolixSite/   Site client ASP.NET Core (code, photos, scripts de lancement)
dataverse/            Partie CRM : modèle de données, rôles, flux, applications
  solutions/          Exports non gérés des solutions ROLIX - Sprint 1, 2, 3
  source/             Dernière solution décompressée, lisible sur GitHub
  donnees-demo.md     Comptes clients de démonstration et données de test
deploiement/          Mise en ligne sur Azure App Service (script et paquet)
docs/
  sae/                Présentation SAE : besoins du client
  backlog/            Backlog des 33 user stories (Excel, Markdown, import Jira)
  sprints/            Contenu et avancement de chaque sprint
  rendus/             Rendus de sprint, captures
  poc/                Documents du POC initial
```

## Architecture

```
Client (navigateur)  ──►  Site ROLIX (ASP.NET Core, Azure App Service)  ──►  API Web Dataverse (OData v4)
                                                                               │
Équipes ROLIX  ──►  Applications Dynamics 365 (CRM, Atelier SAV, boutiques) ──┤
                                                                               │
                                                     Flux Power Automate ◄────┘
```

Le CRM est la seule source de vérité : catalogue et photos, comptes clients (fiche contact), demandes de devis (prospects), demandes SAV, devis, commandes et factures.

## Sprints

Chaque sprint correspond à une solution Power Apps ; un sprint reprend la base du précédent.

| Sprint | Solution (version) | Revue | User stories | Statut | Détail |
| --- | --- | --- | --- | --- | --- |
| Sprint 1 | ROLIX - Sprint 1 (1.1.0.0) | 10/12/2026 | 11 (62 points) | Terminé (US-10 partielle) | [sprint-1](docs/sprints/sprint-1.md) · [rendu](docs/rendus/rendu-sprint-1.md) |
| Sprint 2 | ROLIX - Sprint 2 (1.2.0.0) | 17/12/2026 | 11 (52 points) | À faire (US-16, US-17 commencées) | [sprint-2](docs/sprints/sprint-2.md) |
| Sprint 3 | ROLIX - Sprint 3 (1.3.0.0) | 18/02/2027 | 11 (113 points) | À faire (US-04, US-06 faites en avance) | [sprint-3](docs/sprints/sprint-3.md) |

Backlog complet et questions au client : [docs/backlog/backlog.md](docs/backlog/backlog.md).

## Démarrer

- **Site en local** (Windows, SDK .NET 8 ou plus) : double-clic sur `site-web/RolixSite/Ouvrir-RolixSite-Firefox.cmd`, puis saisir le code affiché sur https://login.microsoft.com/device. Sans connexion, le site tourne en mode démonstration. Détails : [site-web/RolixSite/README.md](site-web/RolixSite/README.md).
- **Site en ligne** : [deploiement/README.md](deploiement/README.md).
- **CRM** : importer une solution de `dataverse/solutions/` dans un environnement Dataverse. Détails : [dataverse/README.md](dataverse/README.md).
- **Comptes de démonstration** : `claire.dubois@exemple.ch` / `Rolix2026!` et quatre autres, voir [dataverse/donnees-demo.md](dataverse/donnees-demo.md).

## Environnement

- Dynamics 365 : `BUT_INFO_SAE_DYYNAMICS_ROLIX` — https://butinfosaedyynamicsrolix.crm17.dynamics.com
- Azure : abonnement Azure for Students, application `rolix-site-emasson`
