# POC ROLIX – CRM Dynamics 365 et site client

Projet BUT Informatique (SAÉ) d'Etienne Masson-Gautier : un POC de CRM pour **ROLIX**, manufacture horlogère fictive de Genève (boutiques de Genève et Lausanne). Le CRM est construit sur Dynamics 365 / Power Apps, avec un site client en C# branché sur le même Dataverse.

## Avancement

| Sprint | Revue | User stories | Force | Statut |
| --- | --- | --- | --- | --- |
| Sprint 1 | 10/12/2026 | 11 | 62 | Terminé : 10 faites et testées, US-10 partielle · [rendu](docs/sprint-1/RENDU-SPRINT-1.md) |
| Sprint 2 | 17/12/2026 | 11 | 52 | À faire |
| Sprint 3 | 18/02/2027 | 11 | 113 | À faire |

Backlog complet (33 user stories, questions client) : [docs/backlog/BACKLOG.md](docs/backlog/BACKLOG.md).

## Contenu du dépôt

```
site/RolixSite/        Site client ASP.NET Core 8 (catalogue, devis, SAV, suivi, boutiques)
dynamics/              Composants Dynamics créés + exports de la solution POC ROLIX par version
docs/backlog/          Backlog Excel d'origine + version Markdown avec statuts
docs/sprint-1/         Rendu du Sprint 1 (réalisation + tests par user story) et captures
docs/poc/              Documents du POC initial : présentation, récapitulatif, scénario de démo
```

## Lancer le site

Prérequis : SDK .NET 8 ou plus. Sous Windows, double-cliquer sur [`site/RolixSite/Lancer-RolixSite.cmd`](site/RolixSite/Lancer-RolixSite.cmd), puis valider le code affiché sur https://login.microsoft.com/device avec un compte de l'environnement Dynamics. Sans connexion, le site tourne en mode démonstration. Détails : [site/RolixSite/README.md](site/RolixSite/README.md).

## Environnement Dynamics

`BUT_INFO_SAE_DYYNAMICS_ROLIX`, solution **POC ROLIX** version 1.1.0.0. Composants et procédure d'import : [dynamics/README.md](dynamics/README.md).
