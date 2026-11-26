namespace LibrarySystem;

class DVD : LibraryItem, IFineable
{
   public int RuntimeMinutes { get; }
   public override int LoanDays => 7;
   private const decimal FinePerDay = 2.00m;

   public DVD(string title, int runtimeMinutes) : base(title)
   {
      if(runtimeMinutes <= 0)
      {
         throw new ArgumentException("Runtime Minutes must be grater than zero.", nameof(runtimeMinutes));
      }

      RuntimeMinutes = runtimeMinutes;
   }
   public decimal CalculateFine(int daysLate)
   {
      if(daysLate <= 0)
      {
         return 0;
      }

      return (daysLate * FinePerDay);
   }

   public override string ToString() => $"[DVD] {base.ToString()}, {RuntimeMinutes} min";
}