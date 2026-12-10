# Cloud Observability Demo

A .NET 8 synthetic API that demonstrates production-minded observability: health/readiness probes, distributed traces, structured logs, custom metrics, KQL investigation queries, and a SEV2 runbook.

## Architecture

```mermaid
flowchart LR
    Client([client]) -->|X-Correlation-ID| API[ASP.NET Core 8 API]
    API -->|traces, metrics, logs| OTel[OpenTelemetry SDK]
    OTel --> AI[(Application Insights)]
    OTel --> Col[(OTLP collector)]
    AI --> KQL[KQL + workbook] --> RB[Incident runbook]
```

- C4-lite, trust boundaries, lab vs production: [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md)
- Sample SLI/SLO table and burn-rate alerting: [`docs/SLO.md`](docs/SLO.md), [`kql/slo-burn-rate.kql`](kql/slo-burn-rate.kql)
- Every response carries `X-Correlation-ID`; the id is in each JSON log scope and on the request span (`correlation.id`), so a support ticket maps straight to a trace.

## Run locally

```powershell
dotnet run --project src/CloudObservabilityDemo
```

```powershell
curl http://localhost:5000/health
curl http://localhost:5000/ready
curl "http://localhost:5000/api/work?delayMs=250"
curl http://localhost:5000/api/fail
```

Container build:

```powershell
docker build -t cloud-observability-demo .
docker run --rm -p 8080:8080 cloud-observability-demo
```

## Telemetry configuration

The service emits OpenTelemetry traces and metrics for ASP.NET Core, outbound HTTP calls, runtime signals, `demo.work.requests`, `demo.work.duration`, and `demo.failures.controlled`. Console logs are JSON and include structured properties.

Set either or both variables in the host environment; neither is required for local execution.

```powershell
$env:APPLICATIONINSIGHTS_CONNECTION_STRING = "InstrumentationKey=...;IngestionEndpoint=https://..."
$env:OTEL_EXPORTER_OTLP_ENDPOINT = "http://localhost:4317"
```

`APPLICATIONINSIGHTS_CONNECTION_STRING` enables Azure Monitor/Application Insights trace and metric export. `OTEL_EXPORTER_OTLP_ENDPOINT` sends traces, metrics, and logs to an OTLP collector. Do not commit connection strings.

## Incident demonstration

1. Start the service with Application Insights or an OTLP backend configured.
2. Create normal load: `1..20 | % { curl "http://localhost:5000/api/work?delayMs=100" }`.
3. Create a controlled error: `1..5 | % { curl http://localhost:5000/api/fail }`.
4. Use `kql/requests.kql`, `kql/failures.kql` and `kql/slo-burn-rate.kql` to identify the error-rate increase, budget burn and correlated operations.
5. Follow `docs/INCIDENT_RUNBOOK.md`; use `docs/APP_INSIGHTS_WORKBOOK.md` to create the supporting workbook.

## Lab limits

This is a synthetic API, not a production platform. It has no authentication, persistence, distributed deployment, alert routing, SLO enforcement (the SLOs in `docs/SLO.md` are illustrative), or live Azure resources. The controlled failure endpoint is deliberately exposed only for a safe demo environment; protect or remove it in any real deployment.

## Portfolio map

This repo is one of ten **portfolio labs for senior cloud / platform roles** (.NET 8, Azure, platform engineering).
Each lab is deliberately scoped and lists its limits; none claims to be a production system.

| Pack | Repo | Focus |
|---|---|---|
| Cloud engineering | [azure-orders-microservice](https://github.com/smarudya/azure-orders-microservice) | Orders API, transactional outbox, Service Bus, problem details |
| Cloud engineering | [dotnet-aci-k8s-lab](https://github.com/smarudya/dotnet-aci-k8s-lab) | Hardened container, Kubernetes probes, HPA, PDB, network policy |
| Cloud engineering | [iac-azure-bicep-terraform](https://github.com/smarudya/iac-azure-bicep-terraform) | Bicep + Terraform, naming and cost-tag conventions, mock-provider tests |
| Cloud engineering | [cloud-observability-demo](https://github.com/smarudya/cloud-observability-demo) | OpenTelemetry, KQL, SLIs/SLOs, burn-rate alerts, incident runbook |
| Cloud engineering | [ai-assist-api-azure](https://github.com/smarudya/ai-assist-api-azure) | Azure OpenAI assist API, per-client rate limits, request size limits |
| Institutional | [entra-oidc-secure-api](https://github.com/smarudya/entra-oidc-secure-api) | Entra ID / OIDC resource server, exact-scope policies, JWKS |
| Institutional | [multi-tenant-saas-dotnet](https://github.com/smarudya/multi-tenant-saas-dotnet) | Tenant isolation, per-tenant quotas and rate limits |
| Institutional | [event-payments-saga](https://github.com/smarudya/event-payments-saga) | Idempotent payments, saga + compensation, outbox, audit |
| Institutional | [gdpr-data-residency-lab](https://github.com/smarudya/gdpr-data-residency-lab) | Fail-closed data residency, PII log redaction |
| Institutional | [platform-golden-path](https://github.com/smarudya/platform-golden-path) | Service template, shared HTTP baseline (ADR-0002), CODEOWNERS |

Every ASP.NET Core API in the portfolio follows the same HTTP baseline: `X-Correlation-ID`, security headers,
RFC 7807 problem details and `/health` + `/ready` probes
([ADR-0002](https://github.com/smarudya/platform-golden-path/blob/main/docs/adr/0002-service-baseline.md)).
