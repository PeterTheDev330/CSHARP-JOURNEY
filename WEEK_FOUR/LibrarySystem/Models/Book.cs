namespace LibrarySystem;

class Book : LibraryItem, IFineable
{
   public string Author { get; }
   private const decimal FinePerDay = 1.00m;
   public override int LoanDays => 14;

   public Book(string title, string author) : base(title)
   {
      if (string.IsNullOrWhiteSpace(author))
      {
         throw new ArgumentException("Author cannot be empty.", nameof(author));
      }

      Author = author;
   }
   public decimal CalculateFine(int daysLate)
   {
      if(daysLate <= 0)
      {
         return 0;
      }

      return (daysLate * FinePerDay);
   }

   public override string ToString() => $"[Book] {base.ToString()} by {Author}";
}