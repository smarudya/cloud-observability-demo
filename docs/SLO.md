# Sample SLIs and SLOs

Illustrative targets for a synthetic API. They show how a team would define, measure and alert on service health;
they are **not** commitments of any real service.

## SLI table

| SLI | Definition (good / valid events) | Source | SLO (28-day) | Error budget |
|---|---|---|---|---|
| Availability | `requests` with `success == true` / all `requests` excluding `/health`, `/ready` | App Insights `requests` | 99.5 % | 0.5 % ≈ 3h 21m |
| Latency | `/api/work` requests with `duration < 300 ms` / all `/api/work` requests | App Insights `requests` | 95 % | 5 % of requests |
| Readiness | minutes where `/ready` returns 200 / total minutes | availability test or probe logs | 99.9 % | ≈ 40 min |
| Dependency health | outbound `dependencies` with `success == true` / all | App Insights `dependencies` | 99.0 % | 1 % |

Excluding probe endpoints keeps synthetic traffic from inflating availability.

## Alerting: multi-window burn rate

| Severity | Long window | Short window | Burn rate | Budget consumed if sustained |
|---|---|---|---|---|
| SEV2 page | 1 h | 5 min | 14.4× | 2 % in 1 h |
| SEV3 ticket | 6 h | 30 min | 6× | 5 % in 6 h |

Query: [`kql/slo-burn-rate.kql`](../kql/slo-burn-rate.kql). Both windows must exceed the threshold, which filters brief spikes.

## Correlation id in investigations

Every response carries `X-Correlation-ID`. The id is:

- in each JSON log line's scope as `CorrelationId` (`AddJsonConsole` with `IncludeScopes`),
- on the request span as tag `correlation.id` (App Insights `customDimensions["correlation.id"]`).

A support ticket that quotes the header value is enough to find the trace:

```kusto
requests
| where tostring(customDimensions["correlation.id"]) == "<value from ticket>"
| project timestamp, name, resultCode, duration, operation_Id
```

W3C `traceparent` stays the cross-service trace context; `X-Correlation-ID` is the human/support handle.
