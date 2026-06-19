# Library Demo: Anemic Layered vs Rich Domain + CQRS

## Purpose

This repository exists to compare two architectural approaches for the same problem domain (a small library lending system):

- **Traditional layered architecture with anemic models**
- **Rich domain model with CQRS (command/query separation)**

The goal is not to declare a single winner, but to show how the same features are expressed differently, and what trade-offs each approach introduces in structure, testability, and change impact.

## Projects

- `LibraryDemo.Anemic`: layered architecture, anemic entities, logic primarily in services/repositories/pages
- `LibraryDemo.Anemic.Tests`: tests for layered services
- `LibraryDemo.RichCqrs`: rich domain + CQRS architecture
- `LibraryDemo.RichCqrs.Tests`: tests for domain rules, command handlers, and query projections

## Architectural Summary

### 1) Layered + Anemic (`LibraryDemo.Anemic`)

- **Entities** are data holders (`Patron`, `Loan`) with little/no business behaviour.
- **Service layer** coordinates business logic (`LoanService`, `LibraryReadService`, `DemoDataService`).
- **Repositories** abstract persistence and expose query shapes used by services.
- **Razor Pages** call services directly.

This keeps behaviour explicit and procedural, and is easy to follow for straightforward CRUD-style flows.

### 2) Rich Domain + CQRS (`LibraryDemo.RichCqrs`)

- **Domain model** owns invariants and behaviour (`Patron.BorrowBook`, `Loan.Extend`).
- **Command handlers** orchestrate mutations (`BorrowBookCommandHandler`, `ExtendLoanCommandHandler`, `SeedDemoDataCommandHandler`).
- **Read side** uses query contracts/projections (`IReadLibraryQueries`, `EfReadLibraryQueries`, read models).
- **Razor Pages** call command handlers for writes and read queries for reads.

This emphasizes explicit domain behaviour and a clean separation between write intent and read projections.

## Feature Parity Implemented

Both applications provide equivalent user-visible functionality:

- Dashboard counts: patrons, active loans, overdue loans
- Register loan workflow
- Extend loan workflow (including blocked reasons and renewal limits)
- Patrons list with search and paging
- Active loans list with filtering and paging
- Overdue loans list with filtering, paging, and days-overdue display
- Demo data seeding (idempotent)
- Status messaging on successful extend actions

## Side-by-Side Comparisons

## A) Where Business Rules Live

### Rule: Max renewals and extension eligibility

- **Anemic**:
  - Policy helper used by services: `LibraryDemo.Anemic/Services/LoanPolicies.cs`
  - Write enforcement: `LibraryDemo.Anemic/Services/LoanService.cs`
  - Read-side eligibility projection: `LibraryDemo.Anemic/Services/LibraryReadService.cs`
- **Rich CQRS**:
  - Domain rule definition: `LibraryDemo.RichCqrs/Domain/LoanRules.cs`
  - Write enforcement inside entity behaviour: `LibraryDemo.RichCqrs/Domain/Loan.cs`
  - Read-side eligibility projection: `LibraryDemo.RichCqrs/Queries/EfReadLibraryQueries.cs`

**Comparison:**
- Anemic approach centralizes procedural logic in services and shared policy helpers.
- Rich approach embeds invariant protection in entities, so calling code cannot bypass behaviour as easily.

## B) Write Flow Shape (Borrow / Extend)

### Borrow

- **Anemic**:
  - UI page calls service: `LibraryDemo.Anemic/Pages/Loans/Register.cshtml.cs`
  - Service performs validation + persistence: `LibraryDemo.Anemic/Services/LoanService.cs`
- **Rich CQRS**:
  - UI page calls command handler: `LibraryDemo.RichCqrs/Pages/Loans/Register.cshtml.cs`
  - Handler loads aggregate and invokes domain method: `LibraryDemo.RichCqrs/Features/Loans/BorrowBook.cs`

### Extend

- **Anemic**:
  - UI page: `LibraryDemo.Anemic/Pages/Loans/Extend.cshtml.cs`
  - Service validates and mutates data: `LibraryDemo.Anemic/Services/LoanService.cs`
- **Rich CQRS**:
  - UI page: `LibraryDemo.RichCqrs/Pages/Loans/Extend.cshtml.cs`
  - Command handler delegates rule enforcement to domain entity: `LibraryDemo.RichCqrs/Features/Loans/ExtendLoan.cs`

**Comparison:**
- Layered flow is direct and compact for simple operations.
- CQRS flow introduces more types but makes intent and boundaries explicit (`Command`, `Handler`, domain behaviour).

## C) Read Flow Shape (Filtering, Paging, Projection)

- **Anemic**:
  - Read orchestration service: `LibraryDemo.Anemic/Services/LibraryReadService.cs`
  - Razor page models bind/filter/paging parameters and call read service:
    - `LibraryDemo.Anemic/Pages/Patrons.cshtml.cs`
    - `LibraryDemo.Anemic/Pages/ActiveLoans.cshtml.cs`
    - `LibraryDemo.Anemic/Pages/Overdue.cshtml.cs`
- **Rich CQRS**:
  - Query contracts + implementation:
    - `LibraryDemo.RichCqrs/Queries/IReadLibraryQueries.cs`
    - `LibraryDemo.RichCqrs/Queries/EfReadLibraryQueries.cs`
  - Explicit query DTOs and read models:
    - `LibraryDemo.RichCqrs/Queries/ActiveLoansQuery.cs`
    - `LibraryDemo.RichCqrs/Queries/OverdueLoansQuery.cs`
    - `LibraryDemo.RichCqrs/Queries/PatronsQuery.cs`
    - `LibraryDemo.RichCqrs/Queries/ReadModels/*`

**Comparison:**
- Layered read service is straightforward and keeps fewer moving parts.
- CQRS read side makes query contracts and projection models first-class, which can scale better for complex reporting/optimized reads.

## D) Seeding / Setup Workflows

- **Anemic**:
  - Seed service + result: `LibraryDemo.Anemic/Services/DemoDataService.cs`
  - Admin page: `LibraryDemo.Anemic/Pages/Admin/Seed.cshtml.cs`
- **Rich CQRS**:
  - Seed command handler: `LibraryDemo.RichCqrs/Features/Setup/SeedDemoData.cs`
  - Admin page: `LibraryDemo.RichCqrs/Pages/Admin/Seed.cshtml.cs`

**Comparison:**
- Both are idempotent and produce equivalent seeded data shape.
- CQRS frames setup as a command operation; layered treats it as a service task.

## E) Test Style and Coupling

- **Anemic tests** tend to use EF Core in-memory setup for service-level verification:
  - `LibraryDemo.Anemic.Tests/Services/LoanServiceTests.cs`
  - `LibraryDemo.Anemic.Tests/Services/LibraryReadServiceTests.cs`
  - `LibraryDemo.Anemic.Tests/Services/DemoDataServiceTests.cs`
- **Rich tests** include highly isolated domain unit tests plus handler/query tests:
  - Domain behaviour: `LibraryDemo.RichCqrs.Tests/Domain/PatronTests.cs`, `LibraryDemo.RichCqrs.Tests/Domain/LoanTests.cs`
  - Commands/queries: `LibraryDemo.RichCqrs.Tests/Features/*`, `LibraryDemo.RichCqrs.Tests/Queries/EfReadLibraryQueriesTests.cs`

**Comparison:**
- Layered testing often exercises more infrastructure even for rule checks.
- Rich domain model enables tighter, infrastructure-light tests for core business rules.

## Practical Trade-Offs Observed

### Layered + Anemic strengths

- Lower conceptual overhead for small teams/features
- Faster onboarding when domain complexity is modest
- Direct, easy-to-trace request-to-service flow

### Layered + Anemic costs

- Rule duplication risk across services/read projections
- Harder to guarantee invariants when behaviour is spread across multiple procedural paths
- Business tests can be more infrastructure-dependent

### Rich Domain + CQRS strengths

- Stronger invariant protection in domain behaviour
- Clear command vs query responsibilities
- Better fit for growing domain complexity and richer business language

### Rich Domain + CQRS costs

- More abstractions and files
- Higher upfront design and maintenance overhead
- Can feel heavy for simple CRUD-like requirements

## Quick Decision Guide

Use this as a practical checklist when deciding between the two approaches.

### Prefer Layered + Anemic when most answers are yes

- The domain is mostly CRUD with limited invariants.
- The team is small and wants low ceremony.
- Delivery speed for straightforward features is the top priority.
- You do not need independent optimization of read and write models.
- You expect modest growth in business complexity.

### Prefer Rich Domain + CQRS when most answers are yes

- Business rules are dense, evolving, and easy to break if scattered.
- You need strong invariant protection close to the domain model.
- Read use-cases are diverse and benefit from dedicated projections.
- You expect increasing complexity and long-term model evolution.
- The team is comfortable with extra abstraction for clearer boundaries.

### Decision heuristic

- If your next 6-12 months look like UI forms over simple data: start layered.
- If your next 6-12 months look like growing policies, exceptions, and reporting: start rich/CQRS.
- If uncertain: begin layered with explicit policy classes and clear service boundaries so migration to richer patterns remains possible.

### Hybrid strategy (often pragmatic)

- Keep simple modules layered and anemic.
- Introduce rich domain + CQRS only in bounded areas where rules and query needs justify it.
- Re-evaluate periodically as complexity changes rather than locking into a single style everywhere.

## How To Run

From repository root:

```bash
dotnet test
```

Run each web app separately:

```bash
dotnet run --project LibraryDemo.Anemic/LibraryDemo.Anemic.csproj
```

```bash
dotnet run --project LibraryDemo.RichCqrs/LibraryDemo.RichCqrs.csproj
```

Then compare behaviours via UI:

- Home dashboards
- Register/Extend loan flows
- Active/Overdue/Patrons list behaviour (filters, paging, status)
- Seed behaviour and idempotency

## Suggested Evaluation Lens

When comparing architecture choices in this repo, focus on:

- **Change impact:** how many files/layers must change for a new rule?
- **Rule safety:** how hard is it to bypass a critical invariant?
- **Read flexibility:** how easily can query outputs evolve independently?
- **Test friction:** how much infrastructure is needed to verify core business behaviour?
- **Team fit:** does the team/domain justify CQRS + rich model complexity?

---

This repo is intentionally educational: both implementations are valid, and the right choice depends on domain complexity, team experience, and expected evolution over time.
