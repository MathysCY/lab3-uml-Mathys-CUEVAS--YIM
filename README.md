# Lab 3 — C# Console Application & OOP Class

A .NET 10 C# console application demonstrating object-oriented programming concepts using the classical `Program` + `Main(string[] args)` structure and a custom `Book` class in the `Lab3MathysC` namespace.

## Project Structure

- `Lab3MathysC.sln` — Visual Studio / .NET solution file
- `Lab3MathysC/Lab3MathysC.csproj` — Console project configuration (`net10.0`)
- `Lab3MathysC/Book.cs` — Custom `Book` class with private backing fields, public properties (`get`/`set`), constructors, and methods
- `Lab3MathysC/Program.cs` — Entry point (`Main`) instantiating `Book` objects and calling properties and methods

## UML Class Diagram (`Book`)

```mermaid
classDiagram
    class Book {
        -string _title
        -string _author
        -int _publicationYear
        -int _pages
        -bool _isAvailable
        +string Title
        +string Author
        +int PublicationYear
        +int Pages
        +bool IsAvailable
        +Book()
        +Book(string title, string author, int publicationYear, int pages, bool isAvailable)
        -int CalculateBookAge()
        +void BorrowBook()
        +void ReturnBook()
        +void DisplayBookInfo()
    }
```

## How to Run

From the repository root:

```bash
cd Lab3MathysC
dotnet run
```

## Expected Output

```text
=== Lab 3: Library Book Management Demo ===

Created Book 1: The Pragmatic Programmer by Andrew Hunt & David Thomas (1999)
----------------------------------------
Title           : The Pragmatic Programmer
Author          : Andrew Hunt & David Thomas
Publication Year: 1999 (27 years old)
Pages           : 352
Status          : Available
----------------------------------------
"The Pragmatic Programmer" has been borrowed.
----------------------------------------
Title           : The Pragmatic Programmer
Author          : Andrew Hunt & David Thomas
Publication Year: 1999 (27 years old)
Pages           : 352
Status          : Borrowed
----------------------------------------
"The Pragmatic Programmer" has been returned.

----------------------------------------
Title           : Clean Code
Author          : Robert C. Martin
Publication Year: 2008 (18 years old)
Pages           : 464
Status          : Available
----------------------------------------
"Clean Code" has been borrowed.
"Clean Code" is currently not available.
"Clean Code" has been returned.
```
