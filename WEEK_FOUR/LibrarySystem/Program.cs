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
               case 6: ListItems(library); break;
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


   // the list of itmes is handled in the following method
   static void ListItems(Library library)
   {
      if(library.Items.Count == 0)
      {
         Console.WriteLine("No items yet.");
         return;
      }

      Console.WriteLine(" ========== ITEMS ========== ");
      foreach(LibraryItem item in library.Items)
      {
         Console.WriteLine(item);
      }
   }

   // the list of members is handled here
   static void ListMemberItems(Library library)
   {
      int memberId = InputHelper.ReadInt("Member id: ", 1, int.MaxValue);
      Member? member = library.FindMember(memberId);

      if(member == null)
      {
         Console.WriteLine("Member not found.");
         return;
      }

      if(member.Borrowed.Count == 0)
      {
         Console.WriteLine($"{member.Name} has nothing borrowed.");
         return;
      }

      Console.WriteLine(member);
      foreach(LibraryItem item in member.Borrowed)
      {
         Console.WriteLine($" {item}");
      }
   }

   // the add book method comes here
   static void AddBook(Library library)
   {
      string title = InputHelper.ReadNonEmpty("Title: ");
      string author = InputHelper.ReadNonEmpty("Author: ");

      var book = new Book(title, author);
      library.AddItem(book);

      Console.WriteLine($"Added: {book}");
   }

   // the add dvd method comes here
   static void AddDvd(Library library)
   {
      string title = InputHelper.ReadNonEmpty("Title: ");
      int runTime = InputHelper.ReadInt("Runtime in minutes: ", 1, 1000);

      var dvd = new DVD(title, runTime);
      library.AddItem(dvd);

      Console.WriteLine($"Added: {dvd}");
   }

   // the register member method comes here
   static void RegisterMember(Library library)
   {
      string name = InputHelper.ReadNonEmpty("Name: ");

      Member member = library.RegisterMember(name);

      Console.WriteLine($"Registered: {member}");
      Console.WriteLine($"Keep this member id for check-outs: {member.Id}");
   }

   // the checkout method comes here
   static void CheckOut(Library library)
   {
      ListItems(library);

      int itemId = InputHelper.ReadInt("Item id: ", 1, int.MaxValue);
      int memberId = InputHelper.ReadInt("Member id: ", 1, int.MaxValue);
      Loan loan = library.Checkout(itemId, memberId);

      Console.WriteLine($"{loan.Member.Name} borrowed \"{loan.Item.Title}\".");
      Console.WriteLine($"Due back on {loan.DueOn:dd MMM yyyy}.");
   }

   // the return method comes here
   static void ReturnItem(Library library)
   {
      int itemId = InputHelper.ReadInt("Item id: ", 1, int.MaxValue);
      int daysLate = InputHelper.ReadInt("Days late (0 if on time): ", 0, 365);
      decimal fine = library.Return(itemId, daysLate);

      string title = library.FindItem(itemId)?.Title ?? "Item";

      if(fine > 0)
      {
         Console.WriteLine($"\"{title}\" returned. Late fee: K{fine:F2}");
      }
      else
      {
         Console.WriteLine($"\"{title}\" returned. No fee.");
      }

   }

   
}
