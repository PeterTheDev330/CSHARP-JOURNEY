using System;

namespace DeliveryPractice
{
   enum OrderStatus
   {
      Pending,
      Shipped,
      Delivered,
      Cancelled
   }

   class Order
   {
      public OrderStatus Status  { get; private get; } = OrderStatus.Pending;

      public void Ship()
      {
         if(Status != OrderStatus.Pending)
         {
            throw new InvalidOperationException("Only pending orders can be shipped.");
         }
         Status = OrderStatus.Shipped;
      }
   }
   class Program
   {

      static string Describe(OrderStatus status) => status switch
      {
         OrderStatus.Pending => "Waiting to be shipped.",
         OrderStatus.Shipped => "On its way.",
         OrderStatus.Delivered=> "Arrived.",
         OrderStatus.Cancelled => "Cancelled.",
         _=> throw new ArgumentOutOfRangeException(nameof(status))
      };

      static void Main(string[] args)
      {
         OrderStatus status = OrderStatus.Pending;
         Console.WriteLine(status);


         if(Enum.TryParse<OrderStatus>("delivered", ignoreCase: true, out OrderStatus parsed))
         {
            Console.WriteLine(parsed);
         }

         foreach(OrderStatus s in Enum.GetValues<OrderStatus>())
         {
            Console.WriteLine($"{(int)s}. {s}");
         }
      }
   }



}