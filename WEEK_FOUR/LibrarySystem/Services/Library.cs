using System;

namespace LibrarySystem;


class Library
{
   private readonly List<LibraryItem> _items = new();
   private readonly List<Member> _members = new();
   private readonly List<Loan> _loans = new();

   public IReadOnlyList<LibraryItem> Items => _items;
   public IReadOnlyList<Member> Members => _members;
   public IReadOnlyList<Loan> ActiveLoans => _loans;

   public void AddItem(LibraryItem item)
   {
      if(item == null)
      {
         throw new ArgumentNullException(nameof(item), "Item cannot be null.");
      }
      _items.Add(item);
   }
   public Member RegisterMember(string name)
   {
      var member = new Member(name);
      _members.Add(member);
      return member;
   }
   public LibraryItem? FindItem(int id) => _items.Find(i => i.Id == id);
   public Member? FindMember(int id) => _members.Find(m => m.Id == id);
   public Loan Checkout(int itemId, int memberId)
   {

      DateTime today = DateTime.Today;

      LibraryItem? item =  FindItem(itemId);
      if(item == null) throw new InvalidOperationException($"No item with id {itemId}.");

      Member? member = FindMember(memberId);
      if(member == null) throw new InvalidOperationException($"No member with id {memberId}.");

      if(item.Status != ItemStatus.Available) throw new InvalidOperationException($"\"{item.Title}\" is not available.");
      if(!member.CanBorrow) throw new InvalidOperationException($"{member.Name} already has {member.MaxLoans} items borrowed.");

      item.MarkBorrowed();
      member.AddBorrowed(item);
      var loan = new Loan(item, member, today, today.AddDays(item.LoanDays));

      _loans.Add(loan);

      return loan;
   }
   public decimal Return(int itemId, int daysLate = 0)
   {
      if(daysLate < 0)
      {
         throw new ArgumentOutOfRangeException(nameof(daysLate), "Days late cannot be negative.");
      }

      Loan? found = null;

      foreach(Loan loan in _loans)
      {
         if(loan.Item.Id == itemId)
         {
            found = loan;
            break;
         }
      }

      if(found == null)
      {
         throw new InvalidOperationException("This item isn't currently borrowed.");
      }

      found.Item.MarkReturned();
      found.Member.RemoveBorrowed(found.Item);
      _loans.Remove(found);

      if(found.Item is IFineable fineable)
      {
         return (fineable.CalculateFine(daysLate));
      }

      return 0m;
      
   }

}