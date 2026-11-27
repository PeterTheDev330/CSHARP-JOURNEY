using System;

namespace LibrarySystem;

class Program
{
   static void Main(string[] args)
   {

      var library = new Library();
      SeedData(library);

      bool running = true;

      while (running)
      {
         Console.Clear();
         ShowMenu();

         int choice = InputHelper.ReadInt("Choose: ", 1, 8);

         try
         {
            switch (choice)
            {
               case 1: AddBook(library); break;
               case 2: AddDvd(library); break;
               case 3: RegisterMember(library); break;
               case 4: CheckOut(library); break;
               case 5: ReturnItem(library); break;
               case 6: List(library); break;
               case 7: ListMemberItems(library); break;
               case 8: running = false; break;
            }
         }
         catch (ArgumentException ex)
         {
            Console.WriteLine($"Rejected: {ex.Message}");
         }
         catch (InvalidOperationException ex)
         {
            Console.WriteLine($"Not possible: {ex.Message}");
         }

         if (running) InputHelper.Pause();
      }

      Console.WriteLine("Goodbye!!");         

   }

   static void ShowMenu()
   {
      Console.WriteLine(" ============= LIBRARY ============= ");
      Console.WriteLine("1. Add Book");
      Console.WriteLine("2. Add DVD");
      Console.WriteLine("3. Register Member");
      Console.WriteLine("4. Checkout Item");
      Console.WriteLine("5. Return Item");
      Console.WriteLine("6. List All Items");
      Console.WriteLine("7. List a Member's Items");
      Console.WriteLine("8. Quit");
   }

   static void SeedData(Library library)
   {
      library.AddItem(new Book("Things Fall Apart", "Chinua Achebe"));
      library.AddItem(new Book("Half of a Yellow Sun", "Chimamanda Ngozi Adichie"));
      library.AddItem(new DVD("Black Panther", 134));
      library.RegisterMember("Peter Simpanzye");
   }


   
}
