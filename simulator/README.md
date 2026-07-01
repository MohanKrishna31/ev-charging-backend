# EV Charging Enterprise CMS — OCPP + MongoDB + SignalR

Working .NET 8 starter for an EV Charging Management System (CMS).

## Included

- OCPP 1.6J JSON-over-WebSocket server
- OCPP 2.0.1 JSON-over-WebSocket server
- Charger authentication with HTTP Basic during WebSocket upgrade
- Live charging detection
- Session tracking
- MeterValues storage
- MongoDB persistence
- REST APIs
- SignalR real-time dashboard updates
- Static web dashboard page
- Charger simulator console app

> This is a production-grade starter architecture, not OCA-certified. Add official schema validation/conformance testing before certification.

## Prerequisites

- .NET 8 SDK
- MongoDB 7+ or Docker

## Start MongoDB with Docker

```bash
docker run -d --name evcms-mongo -p 27017:27017 mongo:7
```

## Build

```bash
dotnet restore
dotnet build -c Release
```

## Run CMS API

```bash
dotnet run --project src/EvCharging.Cms.Api
```

Open dashboard:

```text
http://localhost:5080
```

Swagger:

```text
http://localhost:5080/swagger
```

## Run simulator

OCPP 1.6J:

```bash
dotnet run --project src/EvCharging.Simulator -- cp16
```

OCPP 2.0.1:

```bash
dotnet run --project src/EvCharging.Simulator -- cp201
```

Bad auth test:

```bash
dotnet run --project src/EvCharging.Simulator -- cp16-bad-auth
```

## Demo credentials

```text
CP001 / CP001-DEMO-SECRET
CP201 / CP201-DEMO-SECRET
```

## MongoDB collections

- `chargers`
- `connectors`
- `chargingSessions`
- `meterReadings`
- `ocppMessages`

## Production hardening checklist

- Use `wss://` only.
- Replace demo Basic-auth secrets with Key Vault/HSM-backed credential validation.
- Store hashed secrets, rotate periodically.
- Add mTLS for OCPP Security Profile 3.
- Add official OCPP JSON schema validation.
- Add structured logging, OpenTelemetry, Application Insights/Prometheus.
- Add distributed locks/idempotency for multi-instance deployments.
- Add retention policies for raw OCPP message logs.
- Add automated OCPP conformance tests.
