# Document Type

Dynamic State Document

# Purpose

Track relationships between technologies, architectural concepts, infrastructure components, engineering patterns, and future learning paths.

# Rules

Relationships should:
- remain compact
- remain deterministic
- remain architecture-focused
- avoid unnecessary explanations

Do not:
- duplicate roadmap content
- add long prose
- document unrelated technologies

# Relationship Structure

Technology
 -> related concepts
 -> related technologies
 -> future learning paths

# Knowledge Relationships

ASP.NET Core
 -> REST APIs
 -> middleware
 -> dependency injection
 -> authentication
 -> authorization
 -> microservices
 -> API Gateway

Entity Framework Core
 -> PostgreSQL
 -> transactions
 -> query optimization
 -> repositories
 -> Clean Architecture

Structured Logging
 -> Serilog
 -> observability
 -> monitoring
 -> production diagnostics
 -> OpenTelemetry

Serilog
 -> structured logging
 -> centralized logging
 -> observability pipelines
 -> diagnostics

Docker
 -> Docker Compose
 -> containers
 -> local infrastructure
 -> Kubernetes
 -> CI/CD

Docker Compose
 -> local infrastructure
 -> PostgreSQL
 -> Redis
 -> RabbitMQ
 -> multi-container systems

RabbitMQ
 -> async communication
 -> event-driven architecture
 -> retry patterns
 -> DLQ
 -> outbox pattern
 -> distributed systems

Redis
 -> caching
 -> distributed caching
 -> session management
 -> rate limiting
 -> performance optimization

YARP
 -> API Gateway
 -> reverse proxy
 -> routing
 -> distributed systems
 -> authentication flow

OpenTelemetry
 -> observability
 -> distributed tracing
 -> metrics
 -> Prometheus
 -> Grafana
 -> monitoring pipelines

Prometheus
 -> metrics collection
 -> observability
 -> Grafana
 -> infrastructure monitoring

Grafana
 -> dashboards
 -> observability
 -> monitoring visualization
 -> operational awareness

Kubernetes
 -> orchestration
 -> scaling
 -> cloud-native systems
 -> containers
 -> infrastructure management

CQRS
 -> MediatR
 -> Clean Architecture
 -> modular systems
 -> distributed systems

Domain Events
 -> DDD
 -> distributed systems
 -> event-driven architecture
 -> outbox pattern

Outbox Pattern
 -> RabbitMQ
 -> distributed consistency
 -> retry strategies
 -> event reliability

Saga Pattern
 -> distributed transactions
 -> eventual consistency
 -> event-driven workflows

# Expansion Rule

Add new relationships only when:
- technology becomes active
- implementation begins
- architectural connection becomes relevant

# Long-Term Goal

Build an interconnected engineering knowledge system supporting:
- deterministic progression
- architecture understanding
- technology ecosystem awareness
- distributed systems thinking
- long-term backend engineering growth