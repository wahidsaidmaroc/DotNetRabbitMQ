# Demo1 - RabbitMQ en console

Demo minimale avec deux applications .NET 10 :

- **Producer** : envoie le texte saisi dans la console.
- **Consumer** : affiche le texte recu, puis confirme sa reception (ack).

## Prerequis

- SDK .NET 10.
- RabbitMQ sur `localhost:5672` (compte local par defaut `guest` / `guest`).

Si RabbitMQ n'est pas deja lance, vous pouvez le demarrer avec Docker :

```powershell
docker run -d --name rabbitmq-demo1 -p 127.0.0.1:5672:5672 -p 127.0.0.1:15672:15672 rabbitmq:4-management
```

Interface de gestion : http://localhost:15672 (compte `guest` / `guest`).

## Lancer la demo

Depuis la racine du depot :

```powershell
dotnet build .\Demo1\Demo1.slnx
```

Dans un premier terminal, lancer le consommateur :

```powershell
dotnet run --project .\Demo1\Consumer
```

Dans un second terminal, lancer le producteur :

```powershell
dotnet run --project .\Demo1\Producer
```

Saisir `Bonjour RabbitMQ` dans le producteur : le consommateur affiche
`[Recu] Bonjour RabbitMQ`. Taper `exit` pour fermer le producteur et appuyer sur
Entree dans le consommateur pour le fermer.

## Fonctionnement

```text
Producer -> exchange par defaut -> file demo1_hello -> Consumer
```

Les deux applications declarent la meme file : leur ordre de demarrage est libre.
Si le consommateur est arrete, les messages restent dans la file jusqu'a son retour.
Cette demo utilise une file non durable et des messages non persistants :
ils ne sont pas conserves lors d'un redemarrage de RabbitMQ.
La connexion utilise les valeurs locales par defaut du client RabbitMQ.
Si le serveur est indisponible, l'erreur de connexion est affichee dans le terminal.
