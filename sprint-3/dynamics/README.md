# Partie Dynamics 365 / Power Platform

- Environnement : `BUT_INFO_SAE_DYYNAMICS_ROLIX` (https://butinfosaedyynamicsrolix.crm17.dynamics.com)
- Solution : **ROLIX - Sprint 3** (`ROLIXSprint3`, éditeur préfixe `rlx`), version **1.3.0.0** = fin du Sprint 3 (en cours, base : Sprint 1)

## Export de la solution

Le dossier [`solution/`](solution) reçoit l'export non géré de chaque fin de sprint :

| Version | Fichier | Contenu |
| --- | --- | --- |
| 1.0.0.0 | (non conservé) | POC initial : collections, fidélité, boutiques, apps CRM / Geneviève / Lausagne, flux SAV et fidélité |
| 1.1.0.0 | `POCROLIX_1_1_0_0.zip` | Fin Sprint 1 : composants ci-dessous |

Pour réimporter : make.powerapps.com → Solutions → Importer une solution → choisir le zip.

Pour exporter une nouvelle version : Solutions → ROLIX - Sprint 3 → vérifier la version 1.3.0.0 → Exporter → Non gérée, puis déposer le zip ici.

## Composants ajoutés au Sprint 1

| Type | Nom | User stories |
| --- | --- | --- |
| Colonnes Produit | `rlx_mouvement`, `rlx_materiau`, `rlx_diametre`, `rlx_etancheite`, `rlx_reservemarche` | US-01, US-21, US-22 |
| Colonnes Incident | `rlx_numeroserie`, `rlx_dateachat`, `rlx_priseencharge` (À valider / Acceptée / Refusée), `rlx_motifrefus`, `rlx_etapereparation` (7 étapes), `rlx_diagnostic`, `rlx_travauxrealises` | US-07, US-10, US-15, US-30 |
| Colonne Prospect | `rlx_ProduitSouhaite` (recherche vers Produit) | US-02 |
| Formulaires | ROLIX - Fiche montre · ROLIX - Demande SAV · ROLIX - Prospect · ROLIX - Retour garantie (site) · ROLIX - Demande de devis (site) | US-02, US-07, US-10, US-22, US-30 |
| Ressource web | `rlx_/js/demandesav.js` : motif obligatoire si refus, onglet Atelier visible si acceptée | US-30 |
| Vues | Catalogue montres (tablette) · SAV - Retours en cours · SAV - Retours passés (clôturés) · SAV - Demandes à valider · Atelier - Réparations en cours · Demandes de devis web | US-02, US-15, US-18, US-21, US-30 |
| App | **ROLIX Atelier SAV** (nouvelle) ; ROLIX CRM, Geneviève, Lausagne complétées | US-10, US-15, US-18, US-21, US-30 |
| Rôles | ROLIX - Atelier · ROLIX - Qualité SAV · ROLIX - Site web (utilisateur d'application du site) | US-10, US-15, US-18, US-30 |
| Flux | ROLIX - SAV : décision de prise en charge (acceptée → tâche atelier ; refusée → note + annulation) | US-30 |
| Données | Caractéristiques des 8 montres, lignes produit sur les 5 opportunités | US-22, US-24 |

## Remarques

- Le site Power Pages « ROLIX Clients » créé au début du sprint est remplacé par le site C# (`site/RolixSite`). Il peut être supprimé de l'environnement.
- L'environnement affiche « capacity exceeded » : supprimer les données de test et le site Power Pages libère de la place.
