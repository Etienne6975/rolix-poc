# Déploiement

## Site en ligne (Azure App Service)

- Adresse : https://rolix-site-emasson.azurewebsites.net
- Abonnement Azure for Students, offre gratuite F1, Linux, .NET 10, région Suède centrale
- Groupe de ressources : `rolix-rg-swedencentral`, application : `rolix-site-emasson`

| Fichier | Rôle |
| --- | --- |
| [`azure/deployer-azure.sh`](azure/deployer-azure.sh) | Crée (si besoin) le plan, l'application et ses réglages, puis déploie le paquet |
| [`azure/rolix-site.zip`](azure/rolix-site.zip) | Site compilé (`dotnet publish -c Release`) prêt à déployer |

### Mettre en ligne une nouvelle version

1. Compiler le paquet depuis `site-web/RolixSite` :
   `dotnet publish -c Release -o publish` puis compresser le contenu de `publish/` en `deploiement/azure/rolix-site.zip` et pousser sur GitHub.
2. Dans Azure Cloud Shell (Bash) :
   `curl -sL https://raw.githubusercontent.com/Etienne6975/rolix-poc/main/deploiement/azure/deployer-azure.sh | bash`

### Connexion au CRM

Le site se connecte à Dataverse par code (connexion « appareil ») avec le compte de l'étudiant. Au premier démarrage, le code apparaît uniquement dans le journal du site (portail Azure > rolix-site-emasson > Flux de journaux), jamais sur les pages publiques. La connexion est ensuite gardée, chiffrée, dans `/home/data/rolix`.

En production, on utiliserait une inscription d'application avec le rôle « ROLIX - Site web » (`Dataverse__ClientId` et `Dataverse__ClientSecret` dans les paramètres de l'application).

### Limites de l'offre gratuite

Mise en veille après environ 20 minutes sans visite (premier chargement de 20 à 30 secondes), 60 minutes de calcul par jour.

## Site en local

Voir [`site-web/RolixSite/README.md`](../site-web/RolixSite/README.md) : double-clic sur `Ouvrir-RolixSite-Firefox.cmd`.
