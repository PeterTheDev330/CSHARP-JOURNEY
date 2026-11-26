using System;


namespace StructLesson
{

   struct Point
   {
      public int X { get; }
      public int Y { get; }

      public Point(int x, int y)
      {
         X = x;
         Y = y;
      }

      public override string ToString() => $"{X}, {Y}";
   }

   class Program
   {
      static void Main(string[] args)
      {
         Point p1 = new Point(1, 2);

         Console.WriteLine(p1);
      }
   }
}