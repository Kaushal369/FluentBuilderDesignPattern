# Design Overview

## 📐 Architecture

The **Fluent Builder Design Pattern** demo is intentionally minimalistic to showcase the core concepts without unnecessary complexity. Below is a high‑level view of the components and their relationships:

```mermaid
classDiagram
    direction LR
    class Address {
        <<value object>>
        +string? Street
        +string? City
        +string? State
        +string? ZipCode
        +string? Country
    }
    class Order {
        <<aggregate root>>
        +int Number
        +DateTime CreateDate
        +Address? Address
    }
    class AddressBuilder {
        +AddressBuilder Street(string street)
        +AddressBuilder City(string city)
        +AddressBuilder State(string state)
        +AddressBuilder ZipCode(string zip)
        +AddressBuilder Country(string country)
        +Address Build()
    }
    class OrderBuilder {
        +OrderBuilder WithNumber(int number)
        +OrderBuilder WithCreated(DateTime date)
        +OrderBuilder Address(Action<AddressBuilder> configure)
        +Order Build()
    }
    class Program {
        +static void Main()
    }
    AddressBuilder --> Address : builds
    OrderBuilder --> Order : builds
    OrderBuilder --> AddressBuilder : configures
    Order --> Address : contains
    Program --> OrderBuilder : uses
```

## 🔧 Implementation Details

### 1. Immutability
- All domain objects (`Address` and `Order`) expose **`init`‑only** properties. This ensures that once an instance is built, its state cannot be altered, providing thread‑safety and predictability.

### 2. Fluent API
- Builder methods return the builder instance (`this`) allowing **method chaining**.
- The `Address` builder is nested inside `OrderBuilder` via a lambda (`Address(a => a....)`). This keeps the client code concise while still giving full control over the nested object.

### 3. Separation of Concerns
- Builders encapsulate **validation** and **defaulting** logic. Currently the demo does not enforce validation, but the pattern makes it trivial to add checks (e.g., non‑null street, valid zip code) without polluting the domain objects.

### 4. Extensibility
- Adding new optional fields (e.g., `PhoneNumber` on `Address`) only requires a new method on `AddressBuilder`. Existing client code continues to compile because the builder methods are optional.

## 📋 Suggested Improvements

| Area | Recommendation |
|------|----------------|
| **Validation** | Implement validation in the `Build()` methods (e.g., throw `ArgumentException` if required fields are missing). |
| **Documentation** | Add XML documentation comments (`///`) to public members for IntelliSense support. |
| **Unit Tests** | Create a test project (`FluentBuilderDesignPattern.Tests`) using xUnit or NUnit to verify builder behavior and immutability. |
| **Error Handling** | Consider returning a `Result<T>` or using the **Try‑Pattern** to avoid exceptions for validation failures. |
| **Design Docs** | Keep this `DESIGN.md` up‑to‑date as the project evolves. |
| **Project Structure** | Separate the library (`FluentBuilderDesignPattern`) from the console demo by creating a class‑library project for the domain and builder classes, and a separate console app project for the demo. |
| **CI/CD** | Add a simple GitHub Actions workflow to build and run tests on each push. |

## 📦 Future Enhancements
- **Generic Builder Base**: Introduce a generic `Builder<T>` base class to reduce boilerplate for additional domain objects.
- **Configuration**: Allow builders to accept configuration objects (e.g., `BuilderOptions`) for default values.
- **Serialization**: Provide JSON serialization support for the built objects using `System.Text.Json`.

---

*This file is intended to serve as a living design reference for contributors and maintainers.*
