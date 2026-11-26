using System;

namespace Records
{


   record Person(string Name, int Age);

   class Program
   {
      static void Main(string[] args)
      {
         var personOne = new Person("Peter Simpanzye", 22);

         Console.WriteLine(personOne);

         Console.WriteLine($"My name is {personOne.Name}, and i am {personOne.Age} years old.");

         // to change the values of a record, a new one has to be created. 
         // the one with the needed changes.
         var personTwo = personOne with { Age = 23 };

         Console.WriteLine($"My name is {personTwo.Name}, and i am going to be {personTwo.Age} years old next year.");
      }
   }
}