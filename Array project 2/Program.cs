using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter student grades (0-100) for 5 students");
        int[] grades = new int[5];
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter grade for student {i + 1}: "); 
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int grade) && grade >= 0 && grade <= 100) // Validate input WITH three conditions
            {
                grades[i] = grade; // Store the valid grade in the array
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
                i--; // Decrement i to repeat this iteration
            }
        }

        Console.WriteLine("Student Grades:");
        foreach (int grade in grades)
        {
            Console.WriteLine(grade);
        }

        int sum = 0;
        foreach (int grade in grades)
        {
            sum += grade;
        }
        double average = (double)sum / grades.Length;
        Console.WriteLine($"\nAverage grade = {average}");
    }
}
