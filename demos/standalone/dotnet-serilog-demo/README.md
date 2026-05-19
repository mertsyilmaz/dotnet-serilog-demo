# dotnet-serilog-demo

Structured logging implementation using Serilog in an ASP.NET Core Web API.

## Purpose

Demonstrates production-grade structured logging setup using Serilog with:
- Console and File sinks
- Environment-based log level configuration
- Request logging middleware with RequestId context
- Enrichers for MachineName, ThreadId, and Environment

## Technologies

- ASP.NET Core 8
- Serilog
- Serilog.AspNetCore
- Serilog.Sinks.Console
- Serilog.Sinks.File
- Serilog.Enrichers.Environment
- Serilog.Enrichers.Thread

## Architecture Overview

HTTP requests flow through a custom RequestLoggingMiddleware that generates
a unique RequestId and pushes it into the Serilog LogContext. This RequestId
propagates automatically to all log entries produced during that request,
enabling full request traceability across all layers.

Request
→ RequestLoggingMiddleware (RequestId oluşturulur, LogContext'e eklenir)
→ Controller
→ Service
← Service
← RequestLoggingMiddleware (timing ve status loglanır)

## Features

- Structured JSON log output with key-value properties
- Unique RequestId per request for full traceability
- Daily rolling log files with 7-day retention
- Environment-based minimum log level configuration
- Automatic enrichment with MachineName, ThreadId, Application, Environment

## Repository Structure

dotnet-serilog-demo/
├── src/
│   └── DotnetSerilogDemo.Api/
│       ├── Controllers/
│       ├── Logging/
│       ├── Middleware/
│       ├── Models/
│       └── Services/
├── docs/
└── scripts/

## Setup

### Requirements

- .NET 8 SDK

### Run Locally

Open the solution in Visual Studio and press Ctrl+F5.

API will be available at:
- http://localhost:5258
- https://localhost:7232

## Testing the API

### Create Order

```powershell
Invoke-RestMethod -Method Post `
  -Uri "http://localhost:5258/api/orders" `
  -ContentType "application/json" `
  -Body '{"customerId":"cust-001","productId":"prod-42","quantity":3,"unitPrice":29.99}'
```

### Get Order

```powershell
Invoke-RestMethod -Method Get `
  -Uri "http://localhost:5258/api/orders/{orderId}"
```

### Error Scenario

```powershell
Invoke-RestMethod -Method Post `
  -Uri "http://localhost:5258/api/orders" `
  -ContentType "application/json" `
  -Body '{"customerId":"cust-001","productId":"prod-42","quantity":-1,"unitPrice":29.99}'
```

## Log Levels

| Level | Usage |
|---|---|
| Debug | Routine read operations |
| Information | Important business events |
| Warning | Unexpected but non-critical situations |
| Error | Exceptions and failures |

## Important Engineering Concepts

- Structured logging vs plain text logging
- Log level management per environment
- RequestId pattern for request traceability
- LogContext scope-based property propagation
- Bootstrap logger for startup error capture

## Tradeoffs

- File sink adds I/O overhead — acceptable for development, review for high-throughput production
- In-memory order store resets on restart — intentional, demo scope only
- No global exception handling — covered in next topic

## Related Technologies

- Serilog
- OpenTelemetry
- Seq
- Grafana Loki
- Elasticsearch

## Learning Outcomes

- Understood difference between plain text and structured logging
- Configured Serilog with multiple sinks and enrichers
- Implemented RequestId pattern for full request traceability
- Learned environment-based log level management
- Observed how LogContext propagates properties across all layers