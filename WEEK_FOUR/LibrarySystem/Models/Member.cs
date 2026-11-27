using System;

namespace LibrarySystem;

class Member
{
   public int MaxLoans = 3;

   private static int _nextId = 1;
   private readonly List<LibraryItem> _borrowed = new();

   public int Id { get; }
   public string Name { get; }
   public IReadOnlyList<LibraryItem> Borrowed => _borrowed;
   public bool CanBorrow => _borrowed.Count < MaxLoans;

   public Member(string name)
   {
      if (string.IsNullOrWhiteSpace(name))
      {
         throw new ArgumentException("Name cannot be empty.", nameof(name));
      }

      Name = name.Trim();
      Id = _nextId++;
   }

   internal void AddBorrowed(LibraryItem item)
   {
      if(_borrowed.Count >= MaxLoans)
      {
         throw new InvalidOperationException("Loan limit reached.");
      }
      
      _borrowed.Add(item);
   }

   internal void RemoveBorrowed(LibraryItem item)
   {
      if(_borrowed.Remove(item) == false)
      {
         throw new InvalidOperationException("Book does not exist in your loan records.");
      }

      _borrowed.Remove(item);
   }

   public override string ToString() => $"#{Id} {Name} ({_borrowed.Count} / {MaxLoans} items)";
}