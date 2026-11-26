namespace LibrarySystem;

abstract class LibraryItem
{
   private static int _nextId = 1;

   public int Id { get; }
   public string Title { get; }
   public ItemStatus Status { get; private set; } = ItemStatus.Available;
   public abstract int LoanDays { get; }

   protected LibraryItem(string title)
   {

      if (string.IsNullOrWhiteSpace(title))
      {
         throw new ArgumentException("Title cannot be empty.", nameof(title));
      }

      Id = _nextId++;
      Title = title;
   }
   public void MarkBorrowed()
   {
      if(Status == ItemStatus.Borrowed)
      {
         throw new InvalidOperationException("Book has already been borrowed.");
      }

      Status = ItemStatus.Borrowed;
   }
   public void MarkReturned()
   {
      if(Status != ItemStatus.Borrowed)
      {
         throw new InvalidOperationException("Book hasn't yet been borrowed.");
      }

      Status = ItemStatus.Available;
   }

   public override string ToString() => $"#{Id} {Title} ({Status})";

}