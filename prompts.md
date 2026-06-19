# Prompts used to generate this demo code

The following prompts were used right at the start, but many more followed!

## 1. Create the Anemic version - models & service

Act as an expert .NET architect. I want to build a simple Library Loan system using a traditional, ANEMIC procedural design pattern to use as a baseline comparison for architectural styles.

Please generate the following components based strictly on these rules:

Core Rules to Enforce:

1. Limit: A patron cannot borrow a book if they currently have 5 or more active (unreturned) loans.
2. Penalty: A patron cannot borrow any books if they currently have any active loans where the DueDate is in the past.
3. Extension: A loan can only be renewed/extended a maximum of 2 times.

Architectural Constraints for the Anemic Style:

- Entities must be pure data containers (POCOs) with public properties and public { get; set; } accessors.
- Entities must have no behavior, methods, or validation logic inside them.
- Create an Entity Framework Core 'LibraryDbContext' using local/in-memory configuration.
- Create a procedural 'LoanService' class containing all validation, database orchestration, loop tracking, and transaction management logic for 'BorrowBookAsync' and 'ExtendLoanAsync'.
- Use standard exception throwing for business rule failures.

Please output the clean C# code for the models (Patron, Loan) and the LoanService.

## 2. Create the version with a rich domain model and CQRS features

Act as an expert .NET architect specializing in Domain-Driven Design (DDD) and CQRS. I want to rebuild the exact same Library Loan system, but using a RICH DOMAIN MODEL and a Vertical Slice CQRS architecture.

Please generate the components using the exact same 3 business rules (Limit, Penalty, Extension), adhering to these strict DDD constraints:

Architectural Constraints for the Rich/CQRS Style:

1. Encapsulation: The 'Patron' and 'Loan' entities must completely protect their state. All properties should have 'private set'. No public setters allowed.
2. Behavior: The validation logic and invariants must live directly inside behavioral methods on the entities (e.g., 'Patron.BorrowBook(int bookId)' and 'Loan.Extend()'). It should be impossible to put an entity into an invalid state.
3. Aggregates: 'Patron' is the Aggregate Root. It contains a private backing field list '_loans' exposed only as an 'IReadOnlyCollection<Loan>'.
4. Database Purity: Entities must contain no reference to EF Core or DbContext. Use a private/protected parameterless constructor for EF Core reconstruction.
5. CQRS Handlers: Create a 'BorrowBookCommand' (using C# records for DTOs) and a 'BorrowBookCommandHandler'. The handler must ONLY fetch the Patron aggregate root from the DbContext (using .Include() to eagerly load the active loans), call the domain method on the Patron, and call SaveChangesAsync().

Please output the clean C# code for the Rich Entities and the CQRS command/handler slice.

## 3. Add sample unit tests

I have created two versions of my Library system: an Anemic version where logic is in 'LoanService', and a Rich version where logic is inside the 'Patron' and 'Loan' entities.

Please generate a suite of xUnit unit tests that verify Rule 3 (A loan can only be extended a maximum of 2 times) for BOTH implementations:

1. For the Anemic version: Write a test showing the complexity of testing 'LoanService.ExtendLoanAsync'. Note that you will need to mock or setup an in-memory DbContext populated with dummy data just to execute the service method.
2. For the Rich version: Write a test showing the simplicity of testing the 'Loan.ExtendLoan()' method directly in memory, without creating a database context or mocking any dependencies.

Please write clean, readable xUnit code demonstrating this contrast.
