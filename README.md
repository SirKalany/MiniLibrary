# 📚 DotNetBasics — A Mini Library App

A small C# / .NET 8 console project to learn the fundamentals.

## 🚀 How to run

```bash
# Requires .NET 8 SDK — https://dotnet.microsoft.com/download
cd DotNetBasics
dotnet run
```

---

## 🧠 Concepts covered

| File | Concepts |
|---|---|
| `Models/Book.cs` | Class, Properties, Constructor, Interface, Enum, `override ToString()` |
| `Services/LibraryService.cs` | `List<T>`, LINQ (`Where`, `OrderBy`, `GroupBy`, `Any`, `Count`), nullable types, exception handling (`try/catch`) |
| `Program.cs` | Top-level statements, `while` loop, `switch`, `Console.ReadLine()`, `int.TryParse`, `Enum.TryParse` |

---

## 📁 Project structure

```
DotNetBasics/
├── DotNetBasics.csproj   ← project configuration
├── Program.cs            ← entry point (the menu loop)
├── Models/
│   └── Book.cs           ← data model
└── Services/
    └── LibraryService.cs ← business logic
```

---

## 💡 Things to try next

- Add a `Member` class and track who checked out which book
- Persist books to a JSON file using `System.Text.Json`
- Convert to a Web API using `dotnet new webapi`
- Write unit tests with `dotnet new xunit`
