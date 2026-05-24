using System;

namespace Odd_Even_Checker
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.Write("Enter a number: ");
      string number = Console.ReadLine()!;
      int num = Convert.ToInt32(number);

      if (num % 2 == 0)
      {
        Console.WriteLine($"{num} is even");
      }
      else
      {
        Console.WriteLine($"{number} is odd");
      }

    }
  }
}