using System;

namespace Program
{
  class Modulus
  {
    static void Main(string[] args)
    {
      decimal firstNum = 53m;
      decimal secondNum = 14m;

      decimal modulus = firstNum % secondNum;
      Console.WriteLine(modulus);
    }
  }
}