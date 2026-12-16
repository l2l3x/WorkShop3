using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
          /*  Console.Write("Score: (0-100) : ");
            int score = int.Parse(Console.ReadLine()!);
            string grade;

            if (score >= 80)
            {
                grade = "A";
            }
            else if (score >= 70)
            {
                grade = "B";
            }
            else if (score >= 60)
            {
                grade = "C";
            }
            else if (score >= 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }
            Console.WriteLine($"Your grade is: {grade}"); */




            /*Console.Write("Purchase Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine()!);
            Console.Write("Member (Y/N): ");
            string? Member = Console.ReadLine()!;
            bool isMember = Member.ToUpper() == "Y";
            decimal discount = 0;

            if (amount >= 0)
            {
                if ((isMember && amount >= 1000) || amount >= 2000)
                {
                    discount = amount * 0.10m;
                }
                Console.WriteLine($"Discount: {discount:F2}");
                Console.WriteLine($"Net: {amount - discount:F2}");   
            } else
            {
                Console.WriteLine("Invalid amount");
            } */

            /*Console.WriteLine("1. Add 2. Subtract");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine()!;
            if(choice == "1" || choice == "2")
            {
                Console.Write("Enter first number: ");
                int a = int.Parse(Console.ReadLine()!);
                Console.Write("Enter second number: ");
                int b = int.Parse(Console.ReadLine()!);
                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Result: {a + b}");
                        break;
                    case "2":
                        Console.WriteLine($"Result: {a - b}");
                        break;
                } 

                
            }
            else
            {
                Console.WriteLine("Invalid choice");
            } */

            /*int score;
            Console.Write("Score: (0-100) : ");
            string? input = Console.ReadLine();
            while (!int.TryParse(input, out score) || score < 0 || score > 100)
            {
                if (input == null)
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid: Try again");
                    input = Console.ReadLine();
                }
                Console.WriteLine($"Accepted : {score}"); 
            } */

            /*string? choice;
            do
            {
                Console.WriteLine("1. Hello 0. Exit");
                Console.Write("Choice: ");
                choice = Console.ReadLine();
                if(choice == null)
                {
                    return;
                }
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Hello C#");
                        break;
                    case "0":
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }  while (choice != "0"); */

            /*for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Checking {i}");
                if(i == 3)
                {
                    Console.WriteLine("Found 3");
                    break;
                }
            }

            Console.WriteLine("Odd:");
            for(int i = 1; i <= 5; i++)
            {
                if(i % 2 == 0)
                {
                    continue;
                }
                Console.WriteLine($"{i} "); 
            
            } */


            /*int size = 3;
            for(int row = 1; row <= size; row++)
            {
                for(int col = 1; col <= size; col++)
                {
                    Console.Write($"{row * col,4}");
                }
                Console.WriteLine();
            } */

            string? choice;
    do
{
    Console.WriteLine("\n=== Student Score Analyzer ===");
    Console.WriteLine("1. Individual grade");
    Console.WriteLine("2. Class summary");
    Console.WriteLine("3. Number table");
    Console.WriteLine("4. Search and odd IDs");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");
    choice = Console.ReadLine();
    if (choice == null)
    {
        return;
    }
    switch (choice)
    {
        case "0":
            Console.WriteLine("Goodbye");
            break;
        default:
            Console.WriteLine("Invalid choice");
            break;

            case "1":
                {
                    Console.Write("Score: (0-100) : ");
                    string? input = Console.ReadLine();
                    if(!int.TryParse(input, out int score) || score < 0 || score > 100) {
                        Console.WriteLine("Invalid score");
                        break;
                    }
                
                string grade;
                if (score >= 80)
                {
                    grade = "A";
                }
                else if (score >= 70)
                {
                    grade = "B";
                }
                else if (score >= 60)
                {
                    grade = "C";
                }
                else if (score >= 50)
                {
                    grade = "D";
                }
                else
                {
                    grade = "F";
                }
                
                Console.WriteLine($"Your grade is: {grade}");
                break;
                
                } 
                case "4":
{
    Console.Write("Find ID (1-5): ");
    if (!int.TryParse(Console.ReadLine(), out int target) ||
        target < 1 || target > 5)
    {
        Console.WriteLine("Invalid ID");
        break;
    }
    for (int id = 1; id <= 5; id++)
    {
        Console.WriteLine($"Check ID {id}");
        if (id == target)
        {
            Console.WriteLine($"Found ID {id}");
            break;
        }
    }
    Console.Write("Odd IDs: ");
    for (int id = 1; id <= 5; id++)
    {
        if (id % 2 == 0)
        {
            continue;
        }
        Console.Write($"{id} ");
    }
    Console.WriteLine();
    break;
}
                case "3":
{
    Console.Write("Table size (1-5): ");
    if (!int.TryParse(Console.ReadLine(), out int size) ||
        size < 1 || size > 5)
    {
        Console.WriteLine("Invalid size");
        break;
    }
    for (int row = 1; row <= size; row++)
    {
        for (int column = 1; column <= size; column++)
        {
            Console.Write($"{row * column,4}");
        }
        Console.WriteLine();
    }
    break;
    
}
                case "2":
                
{
    Console.Write("Student count (1-30): ");
    if (!int.TryParse(Console.ReadLine(), out int count) ||
        count < 1 || count > 30)
    {
        Console.WriteLine("Invalid count");
        break;
        
    }
    int total = 0;
    int passed = 0;
    int minScore = 100;
    int maxScore = 0;
    for (int i = 1; i <= count; i++)
    {
        Console.Write($"Score {i} (0-100): ");
        string? input = Console.ReadLine();
        int score;
        while (!int.TryParse(input, out score) ||
               score < 0 || score > 100)
        {
            if (input == null)
            {
                return;
            }
            Console.Write("Invalid; try again: ");
            input = Console.ReadLine();
            
        }
        total = total + score;
        if (score >= 50)
        {
            passed++;
        }
        if (score < minScore)
        {
            minScore = score;
        }
        if (score > maxScore)
        {
            maxScore = score;
        }
        
    }
    double average = (double)total / count;
    Console.WriteLine($"Total: {total}");
    Console.WriteLine($"Average: {average:F2}");
    Console.WriteLine($"Passed: {passed}");
    Console.WriteLine($"Failed: {count - passed}");
    Console.WriteLine($"Min: {minScore}");
    Console.WriteLine($"Max: {maxScore}");
    break;
    
}
                
    }
    
    
} while (choice != "0"); 


        
        }
    }
}
 



