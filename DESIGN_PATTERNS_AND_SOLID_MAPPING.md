# DESIGN_PATTERNS_AND_SOLID_MAPPING

## 1) SOLID Mapping in SIMS Project

### SRP (Single Responsibility Principle)
- `AuthService` handles authentication/registration logic only.
- `AdminService` handles approval workflow only.
- `OrderService` handles checkout/order creation only.
- `PaymentService` handles payment + enrollment transaction flow only.
- `CsvBatchProcessor` handles CSV stream parsing and batch persistence only.
- Controllers are split into six dedicated modules (`AuthController`, `AdminStudentController`, `CourseController`, `CartAndOrderController`, `PaymentController`, `CsvImportController`).

### OCP (Open/Closed Principle)
- Payment behavior is extensible via `IPaymentStrategy` without modifying `PaymentService`.
- Adding a new payment method only requires a new strategy class and DI registration.

### LSP (Liskov Substitution Principle)
- Repositories are consumed through interfaces (`IGenericRepository<T>`, `IUserRepository`, etc.) and can be replaced with test doubles.
- Payment strategies (`BankPaymentStrategy`, `CardPaymentStrategy`) are interchangeable through `IPaymentStrategy`.

### ISP (Interface Segregation Principle)
- Service interfaces are separated by use-case (`IAuthService`, `IOrderService`, `IPaymentService`, `ICsvImportService`, etc.) instead of one large interface.
- Security concerns are separated (`IPasswordHasher`).

### DIP (Dependency Inversion Principle)
- Application services depend on abstractions (`IUnitOfWork`, repositories, strategy interfaces), not concrete EF Core implementations.
- Infrastructure components are injected via DI in `Program.cs`.

---

## 2) Design Pattern Mapping

### Repository Pattern
- Encapsulates data access in `GenericRepository<T>` and specialized repositories (`UserRepository`, `OrderRepository`, etc.).
- Business logic does not directly query `DbContext` for normal CRUD flows.

### Unit of Work Pattern
- `IUnitOfWork` and `UnitOfWork` coordinate repositories and `SaveChangesAsync()` to commit atomic operations.

### Strategy Pattern
- `IPaymentStrategy` with concrete `BankPaymentStrategy` and `CardPaymentStrategy` provides payment-method-specific behavior.

### Factory Pattern
- `PaymentStrategyFactory` resolves strategy instance by selected payment method (`Bank`, `Card`).

### Singleton (Framework-level usage)
- ASP.NET Core configuration and hosting infrastructure are singleton-managed by framework runtime.
- Project-specific services are registered with scoped lifetime where transaction/request boundaries are required.

---

## 3) Clean Architecture Mapping

- **Domain Layer**: entities mapped to strict SQL schema (`USERS`, `STUDENTS`, `ORDERS`, etc.).
- **Application Layer**: DTOs, service contracts, service implementations containing business rules.
- **Infrastructure Layer**: EF Core `SimsDbContext`, repositories, `UnitOfWork`, BCrypt, payment strategy implementations.
- **Presentation Layer (Web)**: MVC controllers + Razor Views + session/auth/AJAX UI interactions.

---

## 4) BTEC LO1-LO4 Criteria Mapping

### LO1: Analyze and design software solutions
- Layered architecture and strict SQL schema mapping demonstrate solution analysis and structured design.
- Separation of responsibilities across controllers/services/repositories shows maintainable architecture planning.

### LO2: Develop software using appropriate tools and techniques
- ASP.NET Core MVC, EF Core, SQL Server, BCrypt, cookie authentication, AJAX, and session state are used in real workflows.
- xUnit + Moq + FluentAssertions provide automated quality assurance.

### LO3: Apply programming paradigms and design patterns
- SOLID principles plus Repository, Unit of Work, Strategy, and Factory patterns are applied in implementation.
- Dependency injection enables low coupling and testability.

### LO4: Evaluate and improve software quality
- Comprehensive tests cover authentication, approval rules, payment transitions, rollback safety, and CSV error handling.
- Layering and abstractions support extension, maintainability, and controlled change impact.
