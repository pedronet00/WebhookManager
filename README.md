# Webhook Manager API

![.NET](https://img.shields.io/badge/.NET-8.0-blue) ![SQLite](https://img.shields.io/badge/Database-SQLite-orange)

API em **ASP.NET Core 8** que recebe e processa webhooks de forma assíncrona, com persistência em **SQLite**.

---

## 🔹 Funcionalidades

- Recebe webhooks via `POST /api/Webhook/receive`
- Armazena eventos no SQLite (`WebhookEvents`)
- Validação de Headers com X-...
- Idempotência com `EventId`
- Processamento assíncrono via `BackgroundService`
- Atualiza status do evento (`Received`, `Processed`, `Failed`)

---

## 🔹 Setup

```bash
git clone https://github.com/pedronet00/WebhookManager.git
cd WebhookManager.API
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
