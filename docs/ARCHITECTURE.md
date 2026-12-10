# Architecture — Cloud Observability Demo

> Portfolio lab for senior cloud / platform roles. Synthetic API; no live Azure resources are provisioned by this repo.

## 1. Context

Shows how a service should be built so on-call engineers can answer "is it broken, for whom, since when, why"
using telemetry rather than guesswork.

## 2. Containers / components

```mermaid
flowchart LR
    subgraph App[Trust boundary: app host / container]
        API[CloudObservabilityDemo<br/>ASP.NET Core 8]
        MW[CorrelationIdMiddleware<br/>+ security headers]
        OTel[OpenTelemetry SDK<br/>traces, metrics, logs]
        API --- MW
        API --- OTel
    end
    Client([client / load script]) -->|X-Correlation-ID| API
    OTel -->|connection string via env| AI[(Application Insights)]
    OTel -->|OTLP| Col[(OTel Collector)]
    AI --> KQL[KQL queries + workbook]
    KQL --> Runbook[INCIDENT_RUNBOOK.md]
```

| Signal | Implementation |
|---|---|
| Liveness / readiness | `/health` (all checks), `/ready` (tagged `ready`) with JSON response writer |
| Traces | ASP.NET Core + HttpClient instrumentation, custom `ActivitySource` |
| Metrics | runtime, HTTP, `demo.work.requests`, `demo.work.duration`, `demo.failures.controlled` |
| Logs | JSON console with scopes (`CorrelationId`), OTLP log export |
| Correlation | `X-Correlation-ID` header ↔ log scope ↔ span tag `correlation.id` |

## 3. Trust boundaries

| Boundary | Concern | Lab control |
|---|---|---|
| Client → API | Header/log injection through correlation id | Length ≤ 64 and `[A-Za-z0-9-_.]` only; otherwise a new id is generated |
| API → telemetry backend | Leaking secrets in config | Connection strings only via environment; none committed |
| Telemetry data | PII in logs | Synthetic payloads only; see `gdpr-data-residency-lab` for redaction patterns |
| `/api/fail` | Abuse of a fault-injection endpoint | Demo only; must be removed or protected outside a lab |

## 4. SLOs

See [`SLO.md`](SLO.md) for the SLI table, burn-rate alerting and correlation-id investigation flow.

## 5. Lab vs production

| Area | Lab | Production |
|---|---|---|
| Backend | optional App Insights / OTLP | Workspace-based App Insights, sampling and retention policy, private link |
| Alerts | documented, not deployed | Scheduled query alerts / Azure Monitor SLO alerts wired to an on-call tool |
| Dashboards | workbook instructions | Workbook as code (Bicep / ARM) |
| Auth | none | Entra ID; fault endpoints removed |
