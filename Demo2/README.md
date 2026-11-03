# Demo1 - Chat RabbitMQ

Deux applications console .NET 10 échangent des messages via RabbitMQ :

- `Producer` demande un nom puis publie les messages saisis.
- `Consumer` affiche les messages reçus avec le nom de l'utilisateur et l'heure.
- Les classes `Utilisateur` et `Message` définissent les données échangées en JSON.

RabbitMQ doit être démarré avec les paramètres définis dans `Producer/appsettings.json` et
`Consumer/appsettings.json` (par défaut `localhost:5672`, identifiants `guest` / `guest`).
Les deux applications doivent utiliser le même exchange, la même queue et la même clé de routage.

Dans deux terminaux, depuis la racine du dépôt :

```powershell
dotnet run --project Demo1\Consumer\Consumer.csproj
dotnet run --project Demo1\Producer\Producer.csproj
```

Le Producer permet de quitter en saisissant `exit`. Le Consumer reste à l'écoute jusqu'à `Ctrl+C`.
