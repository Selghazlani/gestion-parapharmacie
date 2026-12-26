# Configuration

Les valeurs de `appsettings.json` peuvent être remplacées par des variables d'environnement (`Section__Cle`).

| Clé | Rôle |
|---|---|
| `ConnectionStrings:ParapharmacieConnection` | chaîne de connexion SQL Server |
| `Smtp:Host`, `Port`, `User`, `Password`, `EnableSsl`, `From`, `FromName` | envoi des e-mails |
| `Seed:DonneesDemo` | `true` pour insérer les données de démonstration dans une base vide |
| `Seed:MotDePasseGerant`, `Seed:MotDePasseVendeur` | mots de passe à la création des comptes |

## E-mails réels (Gmail, Mailtrap, Brevo)

```json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": "587",
  "User": "votre.adresse@gmail.com",
  "Password": "mot-de-passe-d-application",
  "EnableSsl": "true",
  "From": "votre.adresse@gmail.com",
  "FromName": "Parapharmacie"
}
```

Gmail exige la validation en deux étapes et un **mot de passe d'application**.
Ne publiez jamais ce mot de passe : utilisez les « secrets utilisateur » de Visual Studio ou une variable d'environnement `Smtp__Password`.
