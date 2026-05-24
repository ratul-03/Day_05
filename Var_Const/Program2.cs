using System;

namespace Program
{
  class Var_Const
  {
    static void Main(string[] args)
    {
      // var age = 53;
      // var longNumber = 535333444L;
      // Console.WriteLine(longNumber);

      decimal applePrize = 420.99M;
      const decimal vatPercentage = (12.5M / 100M);
      decimal totalPrize = applePrize + (applePrize * vatPercentage);
      Console.WriteLine($"Total prize is {totalPrize} taka");
    }
  }
}