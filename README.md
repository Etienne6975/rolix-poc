# POC ROLIX – CRM Dynamics 365 et site client

Projet BUT Informatique (SAÉ) d'Etienne Masson-Gautier : un POC de CRM pour **ROLIX**, manufacture horlogère fictive de Genève (boutiques de Genève et Lausanne). Le CRM est construit sur Dynamics 365 / Power Apps (Dataverse), avec un site client en C# branché sur le même Dataverse.

## Une version par sprint

Chaque sprint est une version du projet, avec sa propre solution dans Power Apps : **ROLIX - Sprint 1**, **ROLIX - Sprint 2**, **ROLIX - Sprint 3** (éditeur `rlx`). La solution **POC ROLIX** reste celle du POC initial. Le dossier d'un sprint contient le site et la partie Dynamics **tels qu'ils sont à la fin de ce sprint**. Un nouveau sprint part de la version du sprint précédent.

| Sprint | Solution Power Apps (version) | Revue | User stories | Force | Statut | Dossier |
| --- | --- | --- | --- | --- | --- | --- |
| Sprint 1 | ROLIX - Sprint 1 (1.1.0.0) | 10/12/2026 | 11 | 62 | Terminé (US-10 partielle) | [sprint-1](sprint-1) · [rendu](sprint-1/rendu/RENDU-SPRINT-1.md) |
| Sprint 2 | ROLIX - Sprint 2 (1.2.0.0) | 17/12/2026 | 11 | 52 | À faire, base = Sprint 1 | [sprint-2](sprint-2) |
| Sprint 3 | ROLIX - Sprint 3 (1.3.0.0) | 18/02/2027 | 11 | 113 | À faire, base = Sprint 2 | [sprint-3](sprint-3) |

Backlog complet (33 user stories, questions client) : [docs/backlog/BACKLOG.md](docs/backlog/BACKLOG.md).

## Contenu du dépôt

```
sprint-1/              Version 1.1 : site, Dynamics, rendu et captures du Sprint 1
  site/RolixSite/      Site client ASP.NET Core 8 (catalogue, devis, SAV, suivi, boutiques)
  dynamics/            Composants Dataverse + export de la solution POC ROLIX
  rendu/               Réalisation et tests par user story
sprint-2/              Version 1.2 (en cours) : copie de la base du Sprint 1
sprint-3/              Version 1.3 (à venir) : initialisée avec la base du Sprint 1
docs/backlog/          Backlog Excel d'origine + version Markdown avec statuts
docs/poc/              Documents du POC initial : présentation, récapitulatif, scénario de démo
```

## Lancer le site d'un sprint

Prérequis : SDK .NET 8 ou plus. Sous Windows, double-cliquer sur `sprint-N/site/RolixSite/Lancer-RolixSite.cmd`, puis valider le code affiché sur https://login.microsoft.com/device avec un compte de l'environnement Dynamics. Sans connexion, le site tourne en mode démonstration. Détails : [sprint-1/site/RolixSite/README.md](sprint-1/site/RolixSite/README.md).

## Environnement Dynamics

`BUT_INFO_SAE_DYYNAMICS_ROLIX`, solutions **ROLIX - Sprint 1 / 2 / 3** (une par version) et **POC ROLIX** (POC initial). Composants et procédure d'import ou d'export par version : `sprint-N/dynamics/README.md`.
