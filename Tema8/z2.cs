using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Модель
public class Student
{
    public string Name { get; set; }
    public int Score { get; set; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }
}

// Запись студентов в файл
public class StudentFileWriter
{
    private string filePath = "file.data";

    // Сортировка и запись
    public void WriteSortedStudents(List<Student> students)
    {
        // сортировка по баллам (по убыванию)
        var sorted = students.OrderByDescending(s => s.Score);

        using (StreamWriter writer = new StreamWriter(filePath, false))
        {
            foreach (var student in sorted)
            {
                writer.WriteLine($"{student.Name};{student.Score}");
            }
        }
    }
}

// Точка входа
class Program
{
    static void Main()
    {
        var students = new List<Student>
        {
            new Student("Ivan", 75),
            new Student("Anna", 95),
            new Student("Petr", 60),
            new Student("Maria", 88)
        };

        var writer = new StudentFileWriter();
        writer.WriteSortedStudents(students);

        Console.WriteLine("Данные записаны в file.data");
    }
}