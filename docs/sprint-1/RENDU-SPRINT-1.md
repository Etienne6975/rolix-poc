# POC ROLIX – Rendu du Sprint 1

Version de la solution : **POC ROLIX 1.1.0.0** · Tests réalisés le 7 décembre 2026 · Revue de sprint : 10 décembre 2026

## Synthèse

Les 11 user stories du Sprint 1 (force totale 62) sont réalisées et testées sur les données réelles de l'environnement Dynamics 365 `BUT_INFO_SAE_DYYNAMICS_ROLIX`. Une seule est partielle : US-10 (zéro papier), car il manque la génération d'un bon de restitution.

Le sprint livre deux ensembles :

- **Le CRM Dynamics 365 / Power Apps** (solution « POC ROLIX ») : colonnes, formulaires, vues, une app « ROLIX Atelier SAV », des rôles et un flux de décision SAV. Il sert aux commerciaux, à l'atelier et à l'équipe qualité.
- **Le site client en C#** (ASP.NET Core 8, dossier [`site/RolixSite`](../../site/RolixSite)), branché sur le même Dataverse. Il remplace le site Power Pages et sert aux clients : catalogue, demande de devis, retour sous garantie, suivi de réparation.

| ID | User story | Utilisateur | Force | Où | Statut |
| --- | --- | --- | --- | --- | --- |
| US-15 | Suivre les demandes de réparation | Atelier | 5 | App Atelier SAV + site (suivi) | Fait, testé |
| US-21 | Accéder à la liste des produits sur tablette | Commercial | 3 | Apps CRM / boutiques | Fait, testé |
| US-22 | Voir les caractéristiques des produits | Commercial | 2 | Formulaire Fiche montre | Fait, testé |
| US-01 | Consulter la liste des produits | Client | 3 | Site C# | Fait, testé |
| US-23 | Saisir des opportunités | Commercial | 5 | Apps CRM / boutiques | Fait, testé |
| US-18 | Connaître les retours SAV en cours et passés | Équipe qualité | 5 | App Atelier SAV | Fait, testé |
| US-07 | Demander un retour sous garantie en ligne | Client | 8 | Site C# | Fait, testé |
| US-10 | Supprimer tout support papier | Atelier | 13 | App Atelier SAV (tablette) | Partiel |
| US-24 | Générer des devis | Commercial | 8 | Opportunité → Devis | Fait, testé |
| US-02 | Demander un devis en ligne | Client | 5 | Site C# | Fait, testé |
| US-30 | Valider ou refuser la prise en charge SAV | Équipe qualité | 5 | App Atelier SAV + flux | Fait, testé |

## Architecture

Toutes les interfaces lisent et écrivent dans le même Dataverse : une demande saisie sur le site apparaît aussitôt dans l'app de l'atelier, et le client voit l'étape choisie par l'atelier.

```mermaid
flowchart TB
    Client --> Site["Site client (C#)<br/>ASP.NET Core 8"]
    Commercial --> Apps["Apps commerciales<br/>CRM + 2 boutiques"]
    Atelier --> AppSAV["App ROLIX Atelier SAV<br/>Formulaire Demande SAV, 4 vues"]
    Qualite["Équipe qualité"] --> AppSAV
    Site -- "API Web OData" --> DV
    Apps --> DV
    AppSAV --> DV
    subgraph DV["Dataverse – solution POC ROLIX"]
        direction LR
        P[Montres] --- C[Collections] --- B[Boutiques] --- CT[Contacts]
        L[Prospects] --- O[Opportunités] --- Q[Devis] --- I[Demandes SAV]
    end
    DV -- "à chaque décision SAV" --> PA["Power Automate<br/>tâche atelier, ou note + annulation"]
```

Le détail des composants créés est dans [`dynamics/README.md`](../../dynamics/README.md).

## Détail par user story

Chaque fiche donne ce qui a été construit, les étapes pour le tester, puis le résultat du test. Les tests côté client se font sur le site lancé en local (http://localhost:5093, voir [le README du site](../../site/RolixSite/README.md)).

### US-01 Client : consulter la liste des produits

**Réalisation :** page « Montres » du site C#. Elle lit les produits actifs qui ont un mouvement renseigné, ce qui exclut la prestation « Révision ». Elle propose un filtre par collection et une fiche détaillée par montre. Chaque montre est illustrée par un cadran SVG aux couleurs de son matériau.

**Tester :**

1. Ouvrir http://localhost:5093 puis cliquer sur « Montres ».
2. Vérifier que 8 montres s'affichent avec leur prix en CHF.
3. Cliquer sur le filtre « Royale » : 3 montres restent.
4. Ouvrir une montre : mouvement, boîtier, diamètre, étanchéité et réserve de marche s'affichent.
5. Modifier un prix dans le CRM : le site l'affiche sous 5 minutes (cache).

**Résultat :** 8 montres de 145 000 à 12 500 CHF, filtre Royale = 3, fiche complète. Conforme.

![Catalogue](captures/catalogue-site.png)

### US-21 et US-22 Commercial : liste des produits sur tablette et caractéristiques

**Réalisation :** 5 colonnes ajoutées au produit et remplies pour les 8 montres. Formulaire « ROLIX - Fiche montre » et vue « Catalogue montres (tablette) », ajoutés aux apps ROLIX CRM, Geneviève et Lausagne. Sur tablette, ces apps s'ouvrent dans l'application mobile Power Apps.

**Tester :**

1. Ouvrir l'app « ROLIX Geneviève » (navigateur ou Power Apps mobile sur tablette).
2. Aller dans Produits, choisir la vue « Catalogue montres (tablette) ».
3. Ouvrir une montre : prix et caractéristiques techniques s'affichent.

**Résultat :** la vue renvoie les 8 montres, le formulaire est en place dans les 3 apps. Conforme.

### US-23 Commercial : saisir des opportunités

**Réalisation :** déjà présente dans le CRM. Une ligne produit a été ajoutée à chacune des 5 opportunités existantes pour pouvoir générer des devis.

**Tester :** dans « ROLIX CRM », menu Opportunités, cliquer sur « Nouveau ». Renseigner le client, ajouter une montre dans l'onglet Produits, puis enregistrer.

**Résultat :** 5 opportunités, toutes avec un produit. Conforme.

### US-24 Commercial : générer des devis

**Réalisation :** commande standard « Générer un devis » depuis une opportunité. Elle reprend les produits et la liste de prix « Tarifs ROLIX 2026 (CHF) ».

**Tester :** ouvrir l'opportunité « Chrono Racing - M. Perret » et cliquer sur « Générer un devis ». Vérifier que le devis contient la montre et le prix.

**Résultat :** devis QUO-01000-C3R8S7 généré, 18 900 CHF. Conforme.

### US-02 Client : demander un devis en ligne

**Réalisation :** page « Demande de devis » du site. Elle crée un prospect avec l'origine **Web**, la montre souhaitée (`rlx_ProduitSouhaite`) et le message du client. Le formulaire comporte une protection anti-robot invisible et un jeton anti-falsification.

**Tester :**

1. Sur une fiche montre, cliquer sur « Demander un devis pour cette montre » : la montre est présélectionnée.
2. Remplir nom et e-mail, puis envoyer : la page de confirmation reprend le prénom et la montre.
3. Dans « ROLIX CRM », menu Prospects, ouvrir la vue « Demandes de devis web » : la demande y figure.

**Résultat :** prospect créé, origine Web, montre Royale Grande Complication Platine, visible dans la vue. Conforme.

### US-07 Client : demander un retour sous garantie en ligne

**Réalisation :** page « Service après-vente » du site, pour une garantie, une réparation ou une révision. Le site retrouve le client par son e-mail ou le crée. Il crée ensuite la demande avec l'origine Web et la prise en charge « À valider », puis affiche un numéro de suivi. Le flux existant crée la tâche « Traiter la demande ».

**Tester :**

1. Sur le site, ouvrir « Service après-vente », choisir « Retour sous garantie ».
2. Choisir le modèle, saisir un n° de série, la date d'achat, la boutique et une description. Saisir ses coordonnées, puis envoyer.
3. Noter le numéro affiché (CAS-…).
4. Dans l'app « ROLIX Atelier SAV », vue « SAV - Demandes à valider » : la demande y figure avec tous les champs.

**Résultat :** CAS-01006-C9F0D1 créée : Garantie, Web, À valider, Sport Abysse 300m, RLX-S5-TEST1, achat le 15/06/2025, Boutique Geneviève, tâche créée. Conforme.

### US-30 Équipe qualité : valider ou refuser la prise en charge

**Réalisation :** champ « Prise en charge SAV » (À valider / Acceptée / Refusée) et champ « Motif du refus ». Le script du formulaire rend le motif obligatoire en cas de refus et n'affiche l'onglet Atelier que si la demande est acceptée. Le flux « décision de prise en charge » prend le relais. Si la demande est acceptée, il crée la tâche « Atelier - réceptionner et diagnostiquer ». Si elle est refusée, il ajoute une note avec le motif puis annule la demande.

**Tester :**

1. Dans « ROLIX Atelier SAV », vue « SAV - Demandes à valider », ouvrir une demande.
2. Mettre Décision = Refusée : le champ Motif apparaît et devient obligatoire. Le saisir puis enregistrer.
3. Attendre environ 1 minute et actualiser : la demande est annulée, une note « Prise en charge SAV refusée » porte le motif.
4. Sur une autre demande, mettre Décision = Acceptée : l'onglet Atelier apparaît et la tâche atelier est créée.

**Résultat :** CAS-01006 acceptée : tâche atelier créée. CAS-01007-L6Q9S7 refusée : demande annulée et note avec le motif. La vue « Demandes à valider » est vide après décision. Conforme. Le comportement à l'écran (motif obligatoire, onglet masqué) reste à vérifier manuellement : la décision du test a été envoyée par l'API.

### US-15 Atelier : suivre les demandes de réparation

**Réalisation :** colonne « Étape de réparation » en 7 étapes, de la réception à la restitution. Vue « Atelier - Réparations en cours » (demandes acceptées et ouvertes). Côté client, la page « Suivre ma demande » affiche la frise, avec le numéro et l'e-mail comme contrôle d'accès.

**Tester :**

1. Dans « ROLIX Atelier SAV », vue « Atelier - Réparations en cours », ouvrir une demande et changer l'étape (ex. Diagnostic).
2. Sur le site, « Suivre ma demande » : saisir le numéro et l'e-mail, la frise montre l'étape en cours.
3. Refaire avec un autre e-mail : aucune information n'est donnée.

**Résultat :** CAS-01006 est en Diagnostic dans la vue, la frise du site affiche « Réception » fait et « Diagnostic » en cours. Avec un mauvais e-mail, rien n'est révélé. Conforme.

![Suivi client](captures/suivi-client-CAS-01006.png)

### US-18 Équipe qualité : connaître les retours SAV en cours et passés

**Réalisation :** deux vues sur les demandes de type Réparation, Révision ou Garantie : « SAV - Retours en cours » (ouvertes) et « SAV - Retours passés (clôturés) » (résolues ou annulées).

**Tester :** dans « ROLIX Atelier SAV », ouvrir successivement les deux vues.

**Résultat :** 2 retours en cours, 3 passés (dont la demande refusée). Conforme.

### US-10 Atelier : supprimer tout support papier

**Réalisation :** app « ROLIX Atelier SAV » utilisable sur tablette, avec un onglet Atelier dans la demande (étape, diagnostic, travaux réalisés). Photos et notes vont dans la chronologie, et la tâche atelier est créée automatiquement. Rôles Atelier et Qualité SAV dédiés.

**Tester :** sur tablette (Power Apps mobile), ouvrir une demande acceptée. Remplir diagnostic et travaux, ajouter une photo dans la chronologie, faire avancer l'étape.

**Résultat :** partiel. La saisie atelier est entièrement numérique. Il manque un bon de dépôt / restitution généré automatiquement, par exemple un modèle Word ou un PDF envoyé au client.

## Données de test et limites

**Données de test à supprimer dans le CRM** (toutes au nom de « Test SITE WEB (à supprimer) ») :

- [ ] Prospect « Test SITE WEB (à supprimer) »
- [ ] Demandes CAS-01006-C9F0D1 et CAS-01007-L6Q9S7, avec leurs tâches et leur note
- [ ] Contact « Test SITE WEB (à supprimer) »

**Limites connues :**

- US-10 : pas encore de bon de dépôt / restitution généré automatiquement.
- US-30 : le comportement du formulaire à l'écran (motif obligatoire, onglet Atelier masqué) n'a pas été testé en cliquant.
- Les boutiques n'ont ni adresse ni téléphone dans le CRM : le site affiche « Adresse communiquée lors de la prise de rendez-vous ».
- L'environnement Dataverse signale « capacity exceeded » : à surveiller, car cela peut bloquer des enregistrements.
- Le compte étudiant ne peut pas créer d'inscription d'application dans l'annuaire de l'université : le site utilise donc la connexion par code en développement.

**Suite (Sprint 2, revue le 17/12/2026) :** le flux de décision et la frise de suivi préparent US-29, US-31 et US-32 (informer le client par e-mail). Le formulaire SAV du site pourra servir de base à US-03 (formulaire de contact).
