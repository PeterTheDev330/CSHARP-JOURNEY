using System;

namespace LibrarySystem;


static class InputHelper
{
   public static int ReadInt(string prompt, int min, int max)
   {
      int number;

      Console.Write(prompt);

      while(!int.TryParse(Console.ReadLine(), out number) || number < min || number > max)
      {
         Console.WriteLine($"Enter a whole number between {min} and {max}.");
         Console.Write("Try again: ");
      }

      return number;
   }

   public static string ReadNonEmpty(string prompt)
   {
      Console.Write(prompt);

      string? input = Console.ReadLine();

      while (string.IsNullOrWhiteSpace(input))
      {
         Console.WriteLine("This cannot be empty.");
         Console.Write("Try again: ");
         input = Console.ReadLine();
      }

      return input.Trim();
   }

   public static void Pause(string message = "Press any key to continue...")
   {
      Console.Write(message);
      Console.ReadKey(true);
   }
}