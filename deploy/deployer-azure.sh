#!/usr/bin/env bash
# Met le site client ROLIX en ligne sur Azure App Service (offre gratuite F1, Linux, .NET le plus recent).
# A lancer dans Azure Cloud Shell (Bash) :  curl -sL https://raw.githubusercontent.com/Etienne6975/rolix-poc/main/deploy/deployer-azure.sh | bash
set -euo pipefail
APP="${APP:-rolix-site-emasson}"
PAQUET="https://raw.githubusercontent.com/Etienne6975/rolix-poc/main/deploy/rolix-site.zip"

echo "== 1/5 Fournisseur Microsoft.Web"
az provider register -n Microsoft.Web --wait

echo "== 2/5 Groupe de ressources et plan gratuit (F1)"
RG=""; REGION=""
EXISTANT=$(az webapp list --query "[?name=='$APP'].resourceGroup | [0]" -o tsv)
if [ -n "$EXISTANT" ]; then
  RG="$EXISTANT"; echo "Le site $APP existe deja (groupe $RG) : simple redeploiement."
else
  for L in swedencentral francecentral westeurope northeurope germanywestcentral; do
    if az group create -n "rolix-rg-$L" -l "$L" -o none 2>/dev/null \
       && az appservice plan create -g "rolix-rg-$L" -n rolix-plan --is-linux --sku F1 -l "$L" -o none 2>/dev/null; then
      RG="rolix-rg-$L"; REGION="$L"; break
    fi
    echo "Region $L refusee, essai suivant..."
    az group delete -n "rolix-rg-$L" --yes --no-wait -o none 2>/dev/null || true
  done
  [ -n "$RG" ] || { echo "Aucune region autorisee pour l'abonnement."; exit 1; }
  echo "Region : $REGION"

  echo "== 3/5 Application web $APP"
  # Version .NET la plus recente proposee par Azure (le site, compile en .NET 8, accepte une version superieure).
  RUNTIME=$(az webapp list-runtimes --os-type linux -o tsv | tr '\t' '\n' | grep -i '^DOTNETCORE:' | sort -t: -k2 -V | tail -1)
  echo "Runtime : $RUNTIME"
  az webapp create -g "$RG" -p rolix-plan -n "$APP" --runtime "$RUNTIME" -o none
fi

echo "== 4/5 Configuration"
az webapp config appsettings set -g "$RG" -n "$APP" -o none --settings \
  Dataverse__UseDeviceLogin=true Dataverse__CacheSecondes=60 ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
az webapp config set -g "$RG" -n "$APP" --startup-file "dotnet RolixSite.dll" --https-only true -o none 2>/dev/null \
  || az webapp config set -g "$RG" -n "$APP" --startup-file "dotnet RolixSite.dll" -o none
az webapp update -g "$RG" -n "$APP" --https-only true -o none
az webapp log config -g "$RG" -n "$APP" --application-logging filesystem --docker-container-logging filesystem --level information -o none

echo "== 5/5 Deploiement du paquet"
az webapp deploy -g "$RG" -n "$APP" --src-url "$PAQUET" --type zip --async false -o none

HOTE=$(az webapp show -g "$RG" -n "$APP" --query defaultHostName -o tsv)
echo
echo "Site en ligne : https://$HOTE"
echo "$RG" > ~/rolix-rg.txt; echo "$HOTE" > ~/rolix-hote.txt
curl -s -o /dev/null -m 60 "https://$HOTE/favicon.svg" || true
echo "Journal (code de connexion au CRM) : az webapp log tail -g $RG -n $APP"
