/*Write a program in C# Sharp to create a list of numbers and display numbers greater than 80.
Test Data :
The members of the list are :
55 200 740 76 230 482 95
Expected Output :
The numbers greater than 80 are :
200
740
230
482
95*/

using System;
using System.Linq;

public class NumbersChecker
{
    public static void Main()
    {
        // Create a list of integers
        List<int> numbers = new List<int>() { 55, 200, 740, 76, 230, 482, 95 };

        Console.WriteLine("The members of the list are : " + string.Join(" ", numbers));

        // Filter the list to get numbers greater than 80
        // Using LINQ's Where() method for a concise solution
        IEnumerable<int> numbersGreaterThan80 = numbers.Where(number => number > 80);

        Console.WriteLine("\nThe numbers greater than 80 are : ");
        foreach (int num in numbersGreaterThan80)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine(); // Add a newline at the end for better formatting
    }
}
    