# Gestion d'une Parapharmacie

Application web **ASP.NET Core MVC (.NET 10)** pour gérer les stocks, les ventes, les clients et les commandes fournisseurs d'une parapharmacie.
Projet du module .NET, EMSI 4IIR, encadré par **Mme BENSALAH NOUHAILA**.

![Tableau de bord](docs/captures/06-tableau-de-bord.png)

## Fonctionnalités

| Module | Contenu |
|---|---|
| 1. Stocks | Produits et catégories, recherche/filtre/tri, seuil d'alerte, péremption, historique des mouvements |
| 2. Ventes | Panier en brouillon, contrôle du stock, remises, facture imprimable, annulation |
| 3. Clients | Coordonnées, historique d'achats, fidélité (Bronze/Argent/Or), offres personnalisées |
| 4. Commandes | Fournisseurs, commande, réapprovisionnement des produits sous le seuil, réception (partielle possible) |
| Commun | ASP.NET Core Identity, confirmation d'e-mail, mot de passe oublié, rôles `Gerant` / `Vendeur` |

## Technologies

C#, ASP.NET Core MVC, Razor et Tag Helpers, Entity Framework Core (Code First et migrations), LINQ, SQL Server, ASP.NET Core Identity, SMTP, Bootstrap, Docker Compose.

## Démarrage avec Docker (recommandé)

Prérequis : Docker Desktop (environ 4 Go de RAM libres).

```bash
cp .env.example .env        # Windows : copy .env.example .env
docker compose up --build
```

| Service | Adresse |
|---|---|
| Application | http://localhost:8080 |
| Boîte mail de test (Mailpit) | http://localhost:8025 |
| SQL Server (depuis SSMS) | `localhost,14333`, utilisateur `sa` |

Au premier démarrage, la base est créée (migrations) avec des données de démonstration.

```bash
docker compose down         # arrêter
docker compose down -v      # arrêter et effacer la base
```

Le mot de passe `sa` est fixé à la création du volume : si vous le changez dans `.env`, exécutez `docker compose down -v`.
Sur Mac Apple Silicon, SQL Server s'exécute en émulation `amd64`.

## Démarrage avec Visual Studio

Prérequis : SDK .NET 10 et SQL Server LocalDB.

1. Ouvrir `Parapharmacie.slnx`.
2. Vérifier `ConnectionStrings:ParapharmacieConnection` dans `appsettings.json`.
3. Lancer avec F5. Les migrations sont appliquées au démarrage.

Pour recevoir les e-mails d'inscription sans Docker, renseigner la section `Smtp` (voir [docs/configuration.md](docs/configuration.md)).

## Vérifications manuelles avant la démonstration

Les scénarios ci-dessous sont une **check-list à exécuter sur la machine de l'équipe** avant la présentation. Ils ne constituent pas une déclaration de tests déjà réalisés. Notez le résultat réellement observé et préparez les comptes/données nécessaires.

- [ ] Démarrer l'application avec `docker compose up --build` et ouvrir `http://localhost:8080`.
- [ ] Se connecter avec un compte Gérant, puis vérifier l'accès aux produits, catégories, fournisseurs et commandes.
- [ ] Se connecter avec un compte Vendeur, enregistrer une vente et vérifier qu'un accès réservé au Gérant est refusé.
- [ ] Créer un compte et vérifier l'e-mail de confirmation dans Mailpit (`http://localhost:8025`) ; vérifier aussi le parcours de mot de passe oublié si le temps le permet.
- [ ] Enregistrer une vente avec un produit disponible et vérifier la facture ainsi que la mise à jour du stock.
- [ ] Essayer une quantité supérieure au stock disponible et vérifier que la vente est bloquée.
- [ ] Essayer de vendre un produit dont la date de péremption est dépassée et vérifier que la validation est refusée.
- [ ] Créer une commande fournisseur, enregistrer sa réception et vérifier l'évolution du stock.
- [ ] Vérifier l'historique d'achats d'un client et le calcul des points de fidélité.

Pour chaque scénario, conservez une capture d'écran ou une note du résultat réellement constaté. Ne marquez un scénario comme réussi qu'après l'avoir exécuté.

## Comptes de démonstration

| Rôle | E-mail | Mot de passe par défaut |
|---|---|---|
| Gérant | `gerant1@parapharmacie.ma`, `gerant2@parapharmacie.ma` | `Gerant@123` |
| Vendeur | `vendeur1@parapharmacie.ma`, `vendeur2@parapharmacie.ma` | `Vendeur@123` |

> Ces mots de passe sont publics : à utiliser uniquement pour la démonstration.
> Toute nouvelle inscription reçoit le rôle `Vendeur` après confirmation de l'e-mail ; à restreindre avant un usage réel.

## Structure

```
├── src/Parapharmacie.Web
│   ├── Areas/Identity      # utilisateurs et pages d'authentification
│   ├── Controllers         # un dossier par module
│   ├── Models              # entités par module + ParapharmacieContext
│   ├── Views               # vues Razor
│   ├── Migrations          # Identite/ et Metier/
│   ├── Data/SeedData.cs    # rôles, comptes et données de démonstration
│   └── Services            # envoi d'e-mails
├── docs                    # UML, captures, rapport, configuration
├── docker-compose.yml
└── Dockerfile
```

## Documentation

- [Configuration (SMTP, variables)](docs/configuration.md)
- [Diagrammes UML](docs/uml) : [cas d'utilisation](docs/uml/01-cas-utilisation.png), [classes](docs/uml/02-classes.png), séquences
- [Rapport](docs/rapport)
