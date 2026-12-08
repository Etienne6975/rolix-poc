# Données de démonstration

Cinq clients du CRM ont un compte sur le site, avec le mot de passe `Rolix2026!`. Les données ont été ajoutées aux clients existants : rien n'a été supprimé.

| Client | E-mail (identifiant du site) | Demandes SAV | Devis | Commandes et factures |
| --- | --- | --- | --- | --- |
| Julien Perret | julien.perret@exemple.ch | CAS-01012 Sport Altitude GMT, acceptée automatiquement (règle des 10 000), « Réception de la demande » ; CAS-01004 plainte | QUO-01000 Chrono Racing ; demande de devis web Grande Complication | ORD-01012 / INV-01005 Sport Altitude GMT |
| Claire Dubois | claire.dubois@exemple.ch | CAS-01009 Royale Classique, « Devis à valider par le client » ; CAS-01002 révision terminée | QUO-01003 devis de réparation (850 CHF) | ORD-01008 / INV-01001 Royale Classique Or Blanc |
| Thomas Meyer | thomas.meyer@exemple.ch | CAS-01001, « En réparation » | Demande de devis web Héritage 1897 | ORD-01009 / INV-01002 Sport Chrono Racing Titane |
| Elena Rossi | elena.rossi@exemple.ch | CAS-01010 garantie Genève Lac, « Diagnostic » ; CAS-01003 terminée | QUO-01002 Grande Complication | ORD-01010 / INV-01003 Édition Limitée Genève Lac |
| Sophie Keller | sophie.keller@exemple.ch | CAS-01011 révision Sport Abysse, « Réparation terminée » ; CAS-01000 terminée | QUO-01001 Royale Tourbillon | ORD-01011 / INV-01004 Sport Abysse 300m |

Les commandes sont exécutées et les factures payées. Les onze montres ont une photo dans leur fiche produit. Trois montres coûtent moins de 10 000 CHF, pour montrer la règle de prise en charge dans les deux sens : Sport Urban 38 Acier (7 900 CHF), Royale Petite Seconde Acier (9 500 CHF), Sport Riviera 34 Nacre (5 400 CHF).

## Demandes SAV « À valider » (pour l'équipe qualité)

Créées sans montre identifiée, elles ne sont pas acceptées automatiquement par la règle des 10 000 : l'équipe qualité décide.

| Demande | Client | Cas |
| --- | --- | --- |
| CAS-01013 | Léa Morel | Garantie, montre offerte sans facture, lunette défectueuse |
| CAS-01014 | Marc Favre | Réparation, verre fêlé, montre d'occasion au numéro de série illisible |
| CAS-01015 | Nathalie Girard | Plainte, rayure après une révision |
| CAS-01016 | Antoine Rochat | Garantie, condensation sous le verre |
| CAS-01017 | Elena Rossi | Réparation, Sport Riviera 34 Nacre (5 400 CHF) : sous le seuil, reste à valider |
| CAS-01018 | Julien Perret | Garantie, Sport Urban 38 Acier (7 900 CHF) : sous le seuil, reste à valider |

## Données de test à supprimer avant une mise en production

- Contacts « Test SITE WEB (à supprimer) » et « Test En ligne (à supprimer) », et leurs demandes CAS-01006, CAS-01007, CAS-01008
- Prospect « Test SITE WEB (à supprimer) »
- Commandes et contacts « Test 1 », « Test Automatisations », « Test Révision 5 ans », « Démo Fidélité »
