//using System;

//class Program
//{
//    static void Main()
//    {
//        double num1, num2, num3;
//        bool valid1, valid2, valid3;

//        Console.WriteLine("Safe Average Program (3 Numbers)");

//        // Input and validation for each number
//        Console.Write("Enter first number: ");
//        valid1 = double.TryParse(Console.ReadLine(), out num1);

//        Console.Write("Enter second number: ");
//        valid2 = double.TryParse(Console.ReadLine(), out num2);

//        Console.Write("Enter third number: ");
//        valid3 = double.TryParse(Console.ReadLine(), out num3);

//        // Check if all inputs are valid
//        if (valid1 && valid2 && valid3)
//        {
//            double average = (num1 + num2 + num3) / 3;
//            Console.WriteLine($"Average = {average:F2}"); // F2 → two decimal places
//        }
//        else
//        {
//            Console.WriteLine("Error: Please enter valid numbers!");
//        }
//    }
//}
  double[] values = new double[3];

   for (int i = 0; i < values.Length; i++)
      {
          while (true)
             {
                Console.Write($"Enter number #{i + 1}: ");
                string? s = Console.ReadLine();
                 if (double.TryParse(s, out double n))
                     {
                         values[i] = n;
                         break; // valid number, continue to next slot 
                      }
                 Console.WriteLine("Invalid number. Try again.");
             }
     }

 double sum = 0;
 for (int i = 0; i < values.Length; i++)
      sum += values[i];
 double avg = sum / values.Length;           // double math → keeps fractional part 
  Console.WriteLine($"Average = {avg:F2}");   // F2 → two decimals for consistent 

