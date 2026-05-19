# Document Type

Stable Core Document

# Repository Structure Template

# Purpose

Define repository organization, engineering consistency rules, and structural standards.

# Core Principles

Repositories should remain:
- clean
- deterministic
- maintainable
- architecture-focused
- production-aware

# Recommended Root Structure

/src
/tests
/docs
/docker
/scripts

# Folder Responsibilities

/src
Application source code.

/tests
Unit and integration tests.

/docs
Repository-specific documentation.

/docker
Docker-related files.

/scripts
Automation and utility scripts.

# Naming Rules

Use:
- explicit naming
- technology-focused naming
- deterministic folder names

Avoid:
- vague names
- temporary names
- random abbreviations

# Source Structure Rules

Prefer:
- separation of concerns
- explicit module boundaries
- small focused components
- thin controllers

Avoid:
- mixed responsibilities
- god classes
- large utility folders
- unclear boundaries

# Docker Rules

Docker setup should:
- remain reproducible
- support local development
- remain minimal
- avoid unnecessary complexity

# Documentation Rules

Each repository should include:
- README
- setup instructions
- architecture explanation
- diagrams
- operational notes if relevant

# Diagram Placement Rules

Architecture diagrams:
- editable sources remain in BackendEngineeringJourney assets
- exported visuals may also exist locally if needed

# Screenshot Placement Rules

Repository screenshots should remain:
- minimal
- high-value
- operationally useful

# Commit Rules

Commits should:
- remain focused
- describe engineering intent
- avoid giant mixed changes

Examples:
- Add RabbitMQ consumer retry handling
- Implement Redis distributed cache setup
- Add OpenTelemetry tracing pipeline

# Branch Rules

Prefer:
- small focused feature branches
- deterministic merge flow
- clean commit history

# Testing Rules

Important workflows should include:
- unit tests
- integration tests
- failure scenario validation

# Operational Awareness Rules

Repositories should demonstrate:
- logging awareness
- monitoring awareness
- failure handling
- scalability thinking

# README Consistency Rules

README files should follow:
README_TEMPLATE.md

# Blog Integration Rules

Important repositories should connect to:
- technical article
- architecture diagrams
- learning outcomes
- related technologies

# Long-Term Goal

Build repositories that demonstrate:
- engineering maturity
- architectural thinking
- infrastructure awareness
- production-grade development practices