using System;

internal class Program
{
    static void Main()
    {
        //Console.WriteLine("Hello waad");
/*
        #region 1- Enter a number and print it
        Console.WriteLine("please enter a number");
        Console.Write("number = ");
        int.TryParse(Console.ReadLine(), out int number1);
        Console.Clear();
        Console.WriteLine(number1);
        #endregion
*/

/*
        #region 2- Convert string to integer with non-numeric characters
        Console.WriteLine("please enter your name");
        string name = Console.ReadLine();

        Console.WriteLine("please enter your number");
        int number2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("please enter your salary");
        int salary2 = Convert.ToInt32(Console.ReadLine());

        
        //when use Convert:
        //if return data not matching with datatype will be exception
        //else if return data = null, will be zero
        

        Console.Clear();
        Console.WriteLine(name);
        Console.WriteLine(number2);
        Console.WriteLine(salary2);

        // Using Parse
        Console.WriteLine("please enter your number");
        int number3 = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("please enter your salary:");
        double salary3 = double.Parse(Console.ReadLine() ?? "0");

        
        //when use Parse:
        //if return data not matching with datatype will be exception
        //else if return data = null, will be exception
        

        Console.Clear();
        Console.WriteLine(number3);
        Console.WriteLine(salary3);

        // Using TryParse
        Console.WriteLine("please enter your number");
        int.TryParse(Console.ReadLine() ?? "0", out int num4);

        Console.WriteLine("please enter your salary");
        double.TryParse(Console.ReadLine() ?? "0", out double salary4);

        
        //when use TryParse:
        //TryParse always returns boolean: true = parsed successfully, false = failed
        

        Console.Clear();
        Console.WriteLine(num4);
        Console.WriteLine(salary4);
        #endregion
*/

/*
        #region 3- Perform arithmetic operation with floating-point numbers
        Console.WriteLine("please enter number of value_1");
        double.TryParse(Console.ReadLine() ?? "0", out double value_1);

        Console.WriteLine("please enter number of value_2");
        double.TryParse(Console.ReadLine() ?? "0", out double value_2);

        double sum = value_1 + value_2;
        double diff = value_1 - value_2;

        Console.Clear();
        Console.WriteLine($"Sum = {sum}");
        Console.WriteLine($"Difference = {diff}");

        
        //Arithmetic with floating-point numbers can lead to rounding errors
        //due to precision limits of double type.
        
        #endregion
  */  
    
    }
}
