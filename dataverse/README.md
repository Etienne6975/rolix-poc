# Dataverse (Dynamics 365 / Power Platform)

Toute la partie CRM du projet : modèle de données, applications, rôles, flux et exports de solution.

- Environnement : `BUT_INFO_SAE_DYYNAMICS_ROLIX` — https://butinfosaedyynamicsrolix.crm17.dynamics.com
- Éditeur des solutions : préfixe `rlx`
- Devise : franc suisse (CHF), liste de prix « Tarifs ROLIX 2026 (CHF) »

## Solutions

Une solution par sprint ; chaque sprint reprend la base du précédent. La solution **POC ROLIX** (`POCROLIX`, 1.0.0.0) est le POC initial, livré avant le Sprint 1.

| Solution | Nom unique | Version | Export non géré |
| --- | --- | --- | --- |
| ROLIX - Sprint 1 | `ROLIXSprint1` | 1.1.0.0 | [`solutions/ROLIXSprint1_1_1_0_0.zip`](solutions/ROLIXSprint1_1_1_0_0.zip) |
| ROLIX - Sprint 2 | `ROLIXSprint2` | 1.2.0.0 | [`solutions/ROLIXSprint2_1_2_0_0.zip`](solutions/ROLIXSprint2_1_2_0_0.zip) |
| ROLIX - Sprint 3 | `ROLIXSprint3` | 1.3.0.0 | [`solutions/ROLIXSprint3_1_3_0_0.zip`](solutions/ROLIXSprint3_1_3_0_0.zip) |

Le dossier [`source/ROLIXSprint3`](source/ROLIXSprint3) contient la dernière solution décompressée (`customizations.xml`, flux dans `Workflows/`), lisible directement sur GitHub.

**Importer** : make.powerapps.com > Solutions > Importer une solution > choisir le zip.
**Exporter une nouvelle version** : Solutions > ROLIX - Sprint N > Exporter > Non gérée, puis remplacer le zip dans `solutions/`.

## Modèle de données

### Tables créées

| Table | Rôle |
| --- | --- |
| `rlx_collection` (Collection) | Collections de montres : Royale, Sport, Éditions limitées ; nom, description, positionnement |
| `rlx_mouvementfidelite` (Mouvement de fidélité) | Historique des points de fidélité : client, commande, boutique, points, solde et niveau après mouvement |

### Colonnes ajoutées aux tables standard

| Table | Colonnes | Usage |
| --- | --- | --- |
| Produit (`product`) | `rlx_collectionid`, `rlx_reference`, `rlx_mouvement`, `rlx_materiau`, `rlx_diametre`, `rlx_etancheite`, `rlx_reservemarche`, `rlx_photo` (image principale, pleine résolution) | Fiche montre, catalogue du site, photo affichée sur le site |
| Demande SAV (`incident`) | `rlx_typedemande`, `rlx_numeroserie`, `rlx_dateachat`, `rlx_boutiqueid`, `rlx_priseencharge`, `rlx_motifrefus`, `rlx_etapereparation`, `rlx_diagnostic`, `rlx_travauxrealises`, `rlx_commentairesatisfaction` | Flux SAV de la présentation SAE (diapo 8) |
| Contact (`contact`) | `rlx_comptesiteweb`, `rlx_motdepassesite` (empreinte PBKDF2, jamais en clair), `rlx_derniereconnexionsite`, `rlx_boutiqueid`, `rlx_membrefidelite`, `rlx_niveaufidelite`, `rlx_pointsfidelite`, `rlx_dateadhesion` | Compte client du site, fidélité |
| Prospect (`lead`) | `rlx_produitsouhaite`, `rlx_boutiqueid` | Demande de devis web (reliée au contact par « Contact parent ») |
| Commande, Opportunité | `rlx_boutiqueid` | Boutique de vente |

### Choix (options)

| Colonne | Valeurs |
| --- | --- |
| Type de demande (`rlx_typedemande`) | 721000000 Plainte · 721000001 SAV-Réparation · 721000002 Révision · 721000003 Garantie |
| Prise en charge SAV (`rlx_priseencharge`) | 721000000 À valider · 721000001 Acceptée · 721000002 Refusée |
| Étape de réparation (`rlx_etapereparation`) | 721000000 Réception de la demande · 721000001 Diagnostic · 721000002 Devis à valider par le client · 721000003 En réparation · 721000004 Réparation terminée |

## Applications

| Application | Pour qui | Contenu |
| --- | --- | --- |
| ROLIX CRM | Direction, commerciaux | Clients, prospects, opportunités, devis, commandes, catalogue, fidélité |
| ROLIX Geneviève / ROLIX Lausagne | Boutiques | Vente et clients de la boutique |
| ROLIX Atelier SAV | Atelier, équipe qualité | Demandes SAV, prise en charge, étapes de réparation |

Formulaires : ROLIX - Fiche montre (photo en en-tête) · ROLIX - Demande SAV · ROLIX - Prospect · ROLIX - Retour garantie (site) · ROLIX - Demande de devis (site) · ROLIX - Direction.
Vues : Catalogue montres (tablette) · SAV - Retours en cours · SAV - Retours passés · SAV - Demandes à valider · Atelier - Réparations en cours · Demandes de devis web.

## Rôles de sécurité

Chaque « En tant que… » des user stories correspond à un rôle et à une application.

| Profil des user stories | Rôle | Accès |
| --- | --- | --- |
| Atelier | ROLIX - Atelier | Demandes SAV : lecture, mise à jour de l'étape, du diagnostic et des travaux |
| Équipe qualité | ROLIX - Qualité SAV | App ROLIX Atelier SAV : demandes SAV en lecture et écriture (décision de prise en charge) ; pas d'accès aux devis, prospects, opportunités ni factures |
| Commercial | Salesperson (Dynamics) + ROLIX - Commercial | App ROLIX CRM : produits et collections, prospects, opportunités, devis, factures ; demandes SAV en lecture seule |
| Boutiques | ROLIX - Accès app Geneviève / Lausagne, ROLIX - Magasinier | Application de la boutique |
| Direction | ROLIX - Directeur | Tout le CRM en lecture, tableaux de bord |
| Site web | ROLIX - Site web | Utilisateur d'application du site (lecture catalogue, création prospects, contacts, demandes SAV) |
| Client | Compte du site = fiche contact | Uniquement ses propres demandes, devis, commandes et factures (contrôlé par le site) |

Utilisateurs de démonstration (tous avec le rôle « Utilisateur de base ») :

| Utilisateur | Rôle métier |
| --- | --- |
| Gautier Fayard | Commercial : Salesperson + ROLIX - Commercial |
| Achille Dutel | Équipe qualité : ROLIX - Qualité SAV |
| Etienne Masson | Administrateur système + ROLIX - Directeur |

## Flux Power Automate

| Flux | Déclencheur | Effet |
| --- | --- | --- |
| ROLIX - SAV : prise en charge automatique au-delà de 10 000 | Création d'une demande SAV, ou changement de montre, tant qu'elle est « À valider » | Montre de plus de 10 000 CHF : prise en charge Acceptée + note (diapo 8) |
| ROLIX - SAV : décision de prise en charge | Changement de la prise en charge | Acceptée : tâche pour l'atelier ; Refusée : note avec le motif et annulation |
| ROLIX - SAV : tâche à la création d'une demande | Création d'une demande SAV | Tâche de traitement |
| ROLIX - SAV : relance satisfaction après résolution | Résolution d'une demande | Relance satisfaction |
| ROLIX - SAV : rappel révision 5 ans | Planifié | Rappel de révision des montres achetées il y a 5 ans |
| ROLIX - Commande : boutique automatique | Création d'une commande | Boutique renseignée automatiquement |
| ROLIX - Fidélité : inscription automatique | Création d'un contact | Inscription au programme de fidélité |
| ROLIX - Fidélité : points sur commande exécutée | Commande exécutée | Points crédités, mouvement de fidélité, niveau recalculé |
| ROLIX - Fidélité : correction manuelle des points | Mouvement manuel | Solde corrigé |

## Données de démonstration

Voir [`donnees-demo.md`](donnees-demo.md) : comptes clients du site, commandes, factures, devis et demandes SAV à chaque étape.
