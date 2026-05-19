# Document Type

Stable Core Document

# Purpose

Define repository organization, repository types, naming conventions, and demo lifecycle standards.

# Repository Goals

Repositories should:
- demonstrate real engineering skills
- support portfolio growth
- support technical content creation
- remain focused and maintainable
- avoid tutorial-project appearance

# Repository Categories

Category 1:
Standalone Repository

Category 2:
Grouped Playground Repository

Category 3:
Large Long-Term Project

# Standalone Repository Rules

Use standalone repositories for:
- isolated technologies
- focused implementations
- single-topic demonstrations

Examples:
- RabbitMQ
- Redis
- YARP
- OpenTelemetry
- Rate limiting
- Background workers

# Standalone Repository Naming Rules

Format:
dotnet-{technology}-{purpose}

Examples:
- dotnet-rabbitmq-demo
- dotnet-redis-caching-demo
- dotnet-yarp-gateway-demo
- dotnet-opentelemetry-demo

# Standalone Repository Requirements

Required:
- working implementation
- README
- setup instructions
- diagrams
- screenshots if useful
- docker support if applicable

Optional:
- benchmarks
- deployment examples
- monitoring setup

# Grouped Playground Repository Rules

Use grouped repositories for:
- related patterns
- experimental implementations
- concept collections

Examples:
- distributed-systems-playground
- backend-performance-playground
- dotnet-design-patterns
- reliability-patterns-playground

# Grouped Repository Structure Rules

Each topic should remain isolated internally.

Example:

distributed-systems-playground
- outbox-pattern
- saga-pattern
- idempotency
- distributed-locking

# Large Long-Term Project Rules

Used for:
- enterprise-scale projects
- evolving architecture systems
- multi-service platforms

Examples:
- PortfolioPlatform
- AI-Agent-System
- AI-Requirement-Engineering-Assistant

# Repository Lifecycle

Stage 1:
Topic selection

Stage 2:
Architecture planning

Stage 3:
Implementation

Stage 4:
Documentation

Stage 5:
Diagram creation

Stage 6:
Blog integration

Stage 7:
Repository publishing

# Repository Completion Criteria

A repository is considered complete only if:
- implementation works
- README exists
- architecture is documented
- diagrams are exported
- repository structure is clean
- setup process is reproducible

# Repository README Requirements

README must contain:
- overview
- architecture
- technologies
- setup instructions
- running instructions
- diagrams
- learning goals
- tradeoffs
- related topics

# Repository Structure Rules

Avoid:
- chaotic folder structures
- unrelated experiments
- temporary files
- undocumented scripts
- unclear naming

Prefer:
- deterministic structure
- explicit naming
- small focused modules
- clean separation

# Demo Scope Rules

Demos should:
- stay focused
- demonstrate architecture intentionally
- avoid unnecessary features
- emphasize engineering concepts

# Boilerplate Strategy

Do not create starter templates prematurely.

Create reusable starters only after:
- repeated patterns appear
- multiple repositories share structure
- abstractions become stable

# Project Starter Rules

Project starters should:
- reduce repeated setup work
- remain minimal
- avoid overengineering
- support future demos

Examples:
- aspnetcore-api-starter
- rabbitmq-worker-starter
- dockerized-api-starter
- opentelemetry-starter

# Diagram Requirements

Important repositories should include:
- topology diagrams
- request flow diagrams
- event flow diagrams
- infrastructure diagrams

# Portfolio Integration Rules

Each important repository should connect to:
- blog article
- portfolio project section
- architecture visuals
- GitHub showcase strategy

# Repository Publishing Rules

Repositories should appear:
- clean
- intentional
- educational
- production-aware
- architecture-focused

Avoid:
- random commits
- incomplete documentation
- unclear purpose
- abandoned unfinished demos

# Long-Term Goal

Build a portfolio ecosystem demonstrating:
- backend engineering
- distributed systems understanding
- infrastructure awareness
- architectural thinking
- production-grade development practices

# Local Workspace Placement Rules

Standalone repositories must be created under:
demos/standalone/{repository-name}

Grouped playground repositories must be created under:
demos/playgrounds/{repository-name}

Archived demos must be moved under:
demos/archived/{repository-name}

Do not create demo repositories directly under the workspace root.

Before creating a new demo repository, identify:
- repository type
- local workspace path
- solution name
- project names