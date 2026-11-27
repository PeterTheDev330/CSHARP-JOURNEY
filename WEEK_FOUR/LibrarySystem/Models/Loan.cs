using System;

namespace LibrarySystem;

record Loan(LibraryItem Item, Member Member, DateTime BorrowedOn, DateTime DueOn)
{
   public int DaysLate(DateTime returnedOn) => Math.Max(0, (returnedOn.Date - DueOn.Date).Days);
}