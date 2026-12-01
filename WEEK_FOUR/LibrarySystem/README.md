# Library Management System

A console application written in C# that manages a small library: adding books and DVDs, registering members, checking items out, returning them, and charging late fees. It is the Week 4 build of my 12-week C# roadmap, and its purpose is to practice **inheritance, polymorphism, interfaces, enums and records**.

## Features

- Add books and DVDs to the catalogue
- Register library members
- Check an item out to a member (limit of 3 items per member)
- Return an item, with a late fee calculated for overdue items
- List every item with its current status
- List the items a member currently has borrowed
- Input validation and clear error messages throughout, with no crashes on bad input

## Technologies

- C# on .NET (console application)
- No external packages

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) (the version used by `LibrarySystem.csproj`)
- A terminal, and an editor such as Visual Studio or VS Code

## How to run

```
cd WEEK_FOUR/LibrarySystem
dotnet run
```

## Project structure

```
LibrarySystem/
├── LibrarySystem.csproj
├── Program.cs              # menu and user input/output only
├── Models/
│   ├── ItemStatus.cs       # enum: Available, Borrowed
│   ├── LibraryItem.cs      # abstract base class for everything that can be borrowed
│   ├── Book.cs             # LibraryItem with an author
│   ├── DVD.cs              # LibraryItem with a runtime
│   ├── Member.cs           # a library member and their borrowed items
│   └── Loan.cs             # record: an immutable fact about one checkout
├── Interfaces/
│   └── IFineable.cs        # capability: the item can charge a late fee
├── Services/
│   └── Library.cs          # holds the data and enforces the rules
└── Helpers/
    └── InputHelper.cs      # safe console input (ReadInt, ReadNonEmpty, Pause)
```

## How the pieces fit together

| Type | Kind | Responsibility |
|------|------|----------------|
| `ItemStatus` | enum | The two states an item can be in: `Available` or `Borrowed` |
| `LibraryItem` | abstract class | Shared data (id, title, status), the borrow and return state changes, and an abstract `LoanDays` that each child must define |
| `Book` | class | A `LibraryItem` with an `Author`, a 14-day loan period, and a daily late fee |
| `DVD` | class | A `LibraryItem` with `RuntimeMinutes`, a 7-day loan period, and a higher daily late fee |
| `IFineable` | interface | Promises a `CalculateFine(int daysLate)` method |
| `Member` | class | A member's id, name and borrowed items, with a maximum of 3 loans |
| `Loan` | record | An unchangeable record of one checkout: item, member, borrowed date and due date |
| `Library` | service class | Stores items, members and loans. Validates everything before changing anything |
| `Program` | entry point | Shows the menu and handles user input. Contains no business rules |

## Class relationships

```
LibraryItem (abstract)
├── Book  : IFineable
└── DVD   : IFineable

Library ──has many──> LibraryItem
        ──has many──> Member
        ──has many──> Loan (record)
```

## Business rules

- An item can only be borrowed if it is `Available`
- A member can have at most **3** items borrowed at once
- Loan periods: **14 days** for books, **7 days** for DVDs
- Late fees are charged per day late: a book costs less per day than a DVD. The rates are `const` values in each class, so they are easy to change
- Titles, author names and member names cannot be empty, and a DVD's runtime must be greater than zero
- Returning an item that was not borrowed is rejected
- A failed operation never changes any data

## Design decisions

- **`LibraryItem` is abstract.** There is no such thing as a "generic" library item, only books and DVDs. Making the base class abstract stops anyone from creating one, and the abstract `LoanDays` property forces every new item type to define its own loan period.
- **`IFineable` is an interface, not a method on the base class.** Not every item type will charge late fees. A base-class method would force every child to implement it, or pretend to with a default of zero. With an interface, `Library.Return` only asks `item is IFineable`, so it works with any current or future item type without changes.
- **`Status` has a private setter.** Outside code cannot assign a status directly. It can only call `MarkBorrowed()` or `MarkReturned()`, which enforce the rules and throw an exception if the change is not allowed.
- **`Loan` is a record.** A loan is a fact that has already happened, so it should never change after it is created. Records are immutable and compare by value, which suits that.
- **`Member` is a class.** A member has an identity and changing state (their borrowed items), so a class is the better fit.
- **The `Library` class owns the rules, and `Program.cs` owns the console.** Classes throw exceptions when a rule is broken, and the menu catches them and shows a friendly message. This keeps the logic reusable if the console is ever replaced by a different interface.
- **Everything is validated before anything is changed.** A checkout checks the item, the member, availability and the loan limit first, and only then updates the data, so a failed checkout never leaves things half done.
- **Money uses `decimal`**, never `double`, to avoid rounding errors.

## Menu

```
1. Add book           5. Return item
2. Add DVD            6. List all items
3. Register member    7. List a member's items
4. Check out item     8. Quit
```

Some sample data is loaded at start-up so the program can be tried straight away.

## Testing checklist

| Try | Expected result |
|-----|-----------------|
| Borrow an item that is already borrowed | Rejected, nothing changes |
| Borrow with a member or item id that does not exist | Clear "not found" message |
| Borrow a fourth item with the same member | Rejected |
| Return an item that is not borrowed | Rejected |
| Return a book and a DVD, both 3 days late | Different fines |
| Empty title, empty name, or a runtime of 0 | Rejected |
| Letters where a number is expected | Asked again, no crash |

## Status

Completed tasks are ticked:

- [x] `ItemStatus` enum and `LibraryItem` base class
- [x] `Book` and `DVD`
- [x] `IFineable` implemented by both
- [x] `Member` and `Loan`
- [x] `Library` service class
- [x] Menu in `Program.cs`
- [x] Testing checklist completed
- [x] README design section reviewed

## What I learned

- Using an abstract base class with `abstract` and `override` members
- Choosing an interface for a capability and inheritance for shared identity
- Modelling states with an enum and data with a record
- Encapsulation: private setters, validation in constructors, and classes that protect their own rules
- Throwing exceptions in classes and catching them at the menu

## Possible improvements

- Save and load the catalogue and loans to a JSON file (planned for Week 5)
- Search items by title or author
- Allow items to be reserved
- Add a `Magazine` item type to show how easily the design extends
- Add unit tests (planned for Week 6)

## Developer

Peter Simpanzye (Myself), learning C# as part of a 12-week roadmap toward building a Web API.
