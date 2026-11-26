using System;

namespace LibrarySystem
{
   class Program
   {
      static void Main(string[] args)
      {
         // var book = new Book("Things Fall Apart", "Chinua Achebe");
         // var dvd = new DVD("Black Panther", 134);

         // List<LibraryItem> items = new() { book, dvd};

         // foreach(LibraryItem item in items)
         // {
         //    Console.WriteLine(item);
         // }

         // dvd.MarkBorrowed();
         // Console.WriteLine(dvd);


         List<LibraryItem> items = new()
         {
            new Book("Things Fall Apart", "Chinua Achebe"),
            new DVD("Black Panther", 134)
         };

         foreach(LibraryItem item in items)
         {
            if(item is IFineable fineable)
            {
               Console.WriteLine($"{item.Title}: fine for 3 days late = {fineable.CalculateFine(3):F2}");
            }
         }
      }
   }
}