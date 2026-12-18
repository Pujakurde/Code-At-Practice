using EFDemo.Data;
using EFDemo.Models;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace EFDemo;

internal static class Program
{
    private static void Main()
    {
        try
        {
            using var db = new MySqlDbContext();
            db.Database.Migrate();
            RunMenu(db);
        }
        catch (MySqlException exception) when (exception.Number == 1045)
        {
            Console.Error.WriteLine(
                "MySQL rejected the login. Verify the username and password in the ConnectionStrings:MySql user secret, " +
                "and confirm they work for this MySQL server.");
        }
        catch (InvalidOperationException exception)
        {
            Console.Error.WriteLine(exception.Message);
        }
    }

    private static void RunMenu(MySqlDbContext db)
    {
        while (true)
        {
            Console.WriteLine("\nStudent management");
            Console.WriteLine("1. Add student");
            Console.WriteLine("2. Display students");
            Console.WriteLine("3. Update student");
            Console.WriteLine("4. Delete student");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AddStudent(db);
                    break;
                case "2":
                    DisplayStudents(db);
                    break;
                case "3":
                    UpdateStudent(db);
                    break;
                case "4":
                    DeleteStudent(db);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private static void AddStudent(MySqlDbContext db)
    {
        var name = ReadRequiredText("Name: ");
        var age = ReadInt("Age: ");
        var grade = ReadRequiredText("Grade: ");

        db.Students.Add(new Student { Name = name, Age = age, Grade = grade });
        db.SaveChanges();
        Console.WriteLine("Student added.");
    }

    private static void DisplayStudents(MySqlDbContext db)
    {
        var students = db.Students.AsNoTracking().OrderBy(student => student.Id).ToList();
        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        foreach (var student in students)
        {
            Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
        }
    }

    private static void UpdateStudent(MySqlDbContext db)
    {
        var id = ReadInt("Student id to update: ");
        var student = db.Students.Find(id);
        if (student is null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        student.Name = ReadRequiredText("New name: ");
        student.Age = ReadInt("New age: ");
        student.Grade = ReadRequiredText("New grade: ");
        db.SaveChanges();
        Console.WriteLine("Student updated.");
    }

    private static void DeleteStudent(MySqlDbContext db)
    {
        var id = ReadInt("Student id to delete: ");
        var student = db.Students.Find(id);
        if (student is null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        db.Students.Remove(student);
        db.SaveChanges();
        Console.WriteLine("Student deleted.");
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("A value is required.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Enter a non-negative whole number.");
        }
    }
}
