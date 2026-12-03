
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a regular assignment
        Assignment assignment1 = new Assignment(
            "Samuel Bennett",
            "Multiplication"
        );

        Console.WriteLine(assignment1.GetSummary());
        Console.WriteLine();

        // Create a math assignment
        MathAssignment mathAssignment = new MathAssignment(
            "Roberto Rodriguez",
            "Fractions",
            "7.3",
            "8-19"
        );

        Console.WriteLine(mathAssignment.GetSummary());
        Console.WriteLine(mathAssignment.GetHomeworkList());
        Console.WriteLine();

        // Create a writing assignment
        WritingAssignment writingAssignment = new WritingAssignment(
            "Mary Waters",
            "European History",
            "The Causes of World War II"
        );

        Console.WriteLine(writingAssignment.GetSummary());
        Console.WriteLine(writingAssignment.GetWritingInformation());
    }
}
