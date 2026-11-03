# DotNetRabbitMQ — Communication inter-processus avec RabbitMQ (.NET 10)

> Deux applications console .NET 10 communiquant via **RabbitMQ** : un **Producer** qui envoie des messages et un **Consumer** qui les reçoit et les traite.

Pour une premiere demo minimale avec des messages texte, voir [Demo1](Demo1/README.md).

---

## Table des matières

1. [Architecture du projet](#architecture-du-projet)
2. [Prérequis](#prérequis)
3. [Structure des dossiers](#structure-des-dossiers)
4. [Détail des composants](#détail-des-composants)
5. [Configuration](#configuration)
6. [Installation & Exécution](#installation--exécution)
7. [Flux de données](#flux-de-données)
8. [Gestion des erreurs](#gestion-des-erreurs)
9. [Concepts RabbitMQ utilisés](#concepts-rabbitmq-utilisés)

---

## Architecture du projet

```
┌─────────────────┐         ┌──────────────────────┐         ┌─────────────────┐
│                 │         │     RabbitMQ Broker   │         │                 │
│   Producer      │────────▶│  Exchange (direct)    │────────▶│   Consumer      │
│   (Console)     │  publish│  ┌──────────────┐     │ consume │   (Console)     │
│                 │         │  │  demo_queue   │     │         │                 │
└─────────────────┘         │  └──────────────┘     │         └─────────────────┘
                            └──────────────────────┘
```

- **Producer** : application console interactive. L'utilisateur saisit un texte, le Producer l'encapsule dans un `MessageEnvelope` (JSON) et le publie sur l'exchange.
- **Consumer** : application console qui écoute la queue en continu, désérialise les messages et les affiche. Il acquitte (`ack`) après traitement réussi ou rejette (`nack`) en cas d'erreur.
- **RabbitMQ.Shared** : bibliothèque partagée contenant la configuration, le modèle de données, le gestionnaire de connexion et le service de publication.

---

## Prérequis

| Outil | Version minimale | Lien |
|---|---|---|
| .NET SDK | **10.0** | https://dotnet.microsoft.com/download |
| RabbitMQ Server | **3.12+** | https://www.rabbitmq.com/download.html |
| Erlang/OTP | **25+** | Installé avec RabbitMQ |

> **RabbitMQ Management UI** : accessible sur `http://localhost:15672/` (login : `guest` / `guest`).

---

## Structure des dossiers

```
DotNetRabbitMQ/
├── DotNetRabbitMQDemos.slnx            # Fichier solution
├── README.md                           # Ce fichier
└── src/
    ├── RabbitMQ.Shared/                # Bibliothèque partagée
    │   ├── Configuration/
    │   │   └── RabbitMQSettings.cs     # POCO de configuration
    │   ├── Connection/
    │   │   └── RabbitMQConnectionManager.cs  # Gestion connexion/channel
    │   ├── Models/
    │   │   └── MessageEnvelope.cs      # Modèle de message
    │   ├── Services/
    │   │   └── MessagePublisher.cs     # Service de publication
    │   └── RabbitMQ.Shared.csproj
    │
    ├── RabbitMQ.Producer/              # Application console — envoi
    │   ├── Program.cs                  # Point d'entrée du Producer
    │   ├── appsettings.json            # Configuration RabbitMQ
    │   └── RabbitMQ.Producer.csproj
    │
    └── RabbitMQ.Consumer/              # Application console — réception
        ├── Program.cs                  # Point d'entrée du Consumer
        ├── appsettings.json            # Configuration RabbitMQ
        └── RabbitMQ.Consumer.csproj
```

---

## Détail des composants

### RabbitMQ.Shared

| Fichier | Rôle |
|---|---|
| `RabbitMQSettings` | POCO mappé depuis la section `RabbitMQ` du fichier `appsettings.json`. Contient : hôte, port, credentials, virtual host, noms d'exchange/queue/routing key. |
| `MessageEnvelope` | Modèle métier transporté en JSON. Champs : `Id` (GUID), `Sender`, `Content`, `Timestamp`. |
| `RabbitMQConnectionManager` | Crée la connexion et le channel, déclare l'exchange (direct, durable), la queue (durable) et le binding. Implémente `IAsyncDisposable` pour une libération propre des ressources. |
| `MessagePublisher` | Sérialise un `MessageEnvelope` en JSON UTF-8 et le publie avec des propriétés persistantes (`DeliveryMode.Persistent`). |

### RabbitMQ.Producer

- Charge la configuration depuis `appsettings.json`.
- Initialise la connexion via `RabbitMQConnectionManager`.
- Boucle interactive : l'utilisateur tape un message → publication via `MessagePublisher`.
- Tape `exit` pour quitter proprement.

### RabbitMQ.Consumer

- Charge la configuration depuis `appsettings.json`.
- Initialise la connexion et active le **prefetch = 1** (`BasicQos`) pour du traitement séquentiel.
- Utilise `AsyncEventingBasicConsumer` pour un traitement asynchrone des messages.
- **Ack/Nack** manuels : acquittement après traitement réussi, rejet + requeue en cas d'exception.
- Reste actif via `Task.Delay(Infinite)` avec arrêt propre sur `Ctrl+C`.

---

## Configuration

Le fichier `appsettings.json` (identique dans Producer et Consumer) :

```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "ExchangeName": "demo_exchange",
    "QueueName": "demo_queue",
    "RoutingKey": "demo.key"
  }
}
```

| Paramètre | Description | Valeur par défaut |
|---|---|---|
| `HostName` | Adresse du serveur RabbitMQ | `localhost` |
| `Port` | Port AMQP | `5672` |
| `UserName` | Identifiant | `guest` |
| `Password` | Mot de passe | `guest` |
| `VirtualHost` | Virtual host RabbitMQ | `/` |
| `ExchangeName` | Nom de l'exchange (direct, durable) | `demo_exchange` |
| `QueueName` | Nom de la queue (durable) | `demo_queue` |
| `RoutingKey` | Clé de routage | `demo.key` |

---

## Installation & Exécution

### 1. Vérifier que RabbitMQ est en cours d'exécution

```bash
# Vérifier le management UI
curl http://localhost:15672/
# Ou ouvrir dans le navigateur : http://localhost:15672/
```

### 2. Restaurer les dépendances

```bash
dotnet restore
```

### 3. Lancer le Consumer (Terminal 1)

```bash
dotnet run --project src/RabbitMQ.Consumer
```

Le Consumer affichera :
```
╔══════════════════════════════════════════════╗
║       RabbitMQ Consumer — .NET 10            ║
║  En attente de messages…                     ║
║  Ctrl+C pour quitter                         ║
╚══════════════════════════════════════════════╝
Connecté à RabbitMQ localhost:5672
Queue: demo_queue
```

### 4. Lancer le Producer (Terminal 2)

```bash
dotnet run --project src/RabbitMQ.Producer
```

Le Producer affichera :
```
╔══════════════════════════════════════════════╗
║       RabbitMQ Producer — .NET 10            ║
║  Tapez un message puis Entrée pour envoyer   ║
║  Tapez 'exit' pour quitter                   ║
╚══════════════════════════════════════════════╝
Connecté à RabbitMQ localhost:5672
Exchange: demo_exchange | Queue: demo_queue | RoutingKey: demo.key

[Producer] > Bonjour RabbitMQ!
  ✔ Message envoyé [3fa85f64-5717-4562-b3fc-2c963f66afa6] à 14:30:25.123
```

Le Consumer recevra immédiatement :
```
  ✔ Message reçu [3fa85f64-5717-4562-b3fc-2c963f66afa6]
    De       : Producer-Console
    Contenu  : Bonjour RabbitMQ!
    Horodatage: 2026-04-03 14:30:25.123
```

---

## Flux de données

```
Utilisateur          Producer              RabbitMQ                Consumer
    │                    │                    │                       │
    │── saisie texte ──▶ │                    │                       │
    │                    │── MessageEnvelope ──▶                       │
    │                    │   (JSON / UTF-8)   │                       │
    │                    │                    │── delivery ──────────▶ │
    │                    │                    │                       │── désérialise
    │                    │                    │                       │── affiche
    │                    │                    │◀── BasicAck ──────── │
    │                    │                    │                       │
```

1. L'utilisateur tape un texte dans le Producer.
2. Le Producer crée un `MessageEnvelope`, le sérialise en JSON et le publie sur `demo_exchange` avec la routing key `demo.key`.
3. RabbitMQ route le message vers `demo_queue` (binding direct).
4. Le Consumer reçoit le message, le désérialise, l'affiche et envoie un `BasicAck`.
5. RabbitMQ supprime le message de la queue.

---

## Gestion des erreurs

| Scénario | Comportement |
|---|---|
| RabbitMQ indisponible | Exception au démarrage avec message explicite |
| Message mal formé (Consumer) | `BasicNack` + requeue pour retraitement |
| Perte de connexion | Le `ConnectionFactory` gère la reconnexion automatique |
| Messages persistants | `DeliveryMode.Persistent` garantit la survie au redémarrage du broker |
| Queue durable | La queue survit au redémarrage de RabbitMQ |

---

## Concepts RabbitMQ utilisés

| Concept | Détail |
|---|---|
| **Exchange Direct** | Route les messages vers les queues dont la binding key correspond exactement à la routing key |
| **Queue Durable** | Persiste sur disque, survit au redémarrage du broker |
| **Message Persistent** | `DeliveryMode = Persistent` — le message est écrit sur disque |
| **Manual Ack** | Le consumer acquitte explicitement après traitement (`autoAck: false`) |
| **Prefetch (QoS)** | `prefetchCount: 1` — un seul message à la fois par consumer, répartition équitable |
| **AsyncEventingBasicConsumer** | Consumer asynchrone natif, compatible avec `async/await` |