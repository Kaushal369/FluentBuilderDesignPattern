# Fluent Builder Design Pattern Demo

## 📖 Overview

This repository contains a **concise C# example** that demonstrates the **Fluent Builder** design pattern. The pattern enables the construction of complex objects (e.g., `Order` with an embedded `Address`) through a readable, chain‑able API while keeping the construction logic encapsulated in dedicated builder classes.

The project includes:
- `Address` – a simple immutable value object.
- `Order` – the aggregate root that references an `Address`.
- `AddressBuilder` & `OrderBuilder` – fluent builders that guide the creation of the above objects.
- `Program.cs` – a tiny console app that showcases the pattern in action.

## ✨ Features
- **Immutability** – objects are created with `init`‑only properties.
- **Fluent API** – method chaining for a clean, expressive construction syntax.
- **Separation of concerns** – builders encapsulate validation and defaulting logic.
- **Extensible** – easy to add new optional fields without breaking existing client code.

## 🛠️ Prerequisites
- .NET SDK **6.0** or later (the project targets `net10.0`).
- A C#‑compatible IDE or editor (e.g., Visual Studio, VS Code with C# extension).

## ▶️ Build & Run
```powershell
# Clone the repo (if you haven't already)
git clone <repo‑url>
cd FluentBuilderDesignPattern

# Restore NuGet packages and build
dotnet build

# Run the console demo
dotnet run
```
You should see an output similar to:
```
Order Number: 10, Created Date: 2026‑03‑04 00:00:00, Address: MangalMurti Appartment, Pune, Maharashtra, 123456, India
```

## 📚 Usage Example
```csharp
var order = OrderBuilder.Entry()
    .WithNumber(10)
    .WithCreated(DateTime.Now)
    .Address(a => a
        .Street("MangalMurti Appartment")
        .City("Pune")
        .State("Maharashtra")
        .ZipCode("123456")
        .Country("India"))
    .Build();

Console.WriteLine(order);
```
The lambda passed to `Address` receives an `AddressBuilder`, allowing nested fluent construction.

## 🏗️ Project Structure
```
FluentBuilderDesignPattern/
├─ Address.cs            # Immutable address value object
├─ AddressBuilder.cs     # Fluent builder for Address
├─ Order.cs              # Immutable order aggregate
├─ OrderBuilder.cs       # Fluent builder for Order (includes nested AddressBuilder)
├─ Program.cs            # Demo console application
├─ FluentBuilderDesignPattern.csproj
└─ README.md             # This file
```

