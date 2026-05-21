/******************************************************************************

                            Online C# Compiler.
                Code, Compile, Run and Debug C# program online.
Write your code in this editor and press "Run" button to execute it.

*******************************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem
{
    // Step 1 - Create Student Class
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public double Grade { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Step 2 - Add Sample Data
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "Ali", Age = 20, Department = "CS", Grade = 90 },
                new Student { Id = 2, Name = "Sara", Age = 22, Department = "IT", Grade = 75 },
                new Student { Id = 3, Name = "Mona", Age = 21, Department = "CS", Grade = 88 },
                new Student { Id = 4, Name = "Omar", Age = 23, Department = "IS", Grade = 60 },
                new Student { Id = 5, Name = "Lina", Age = 20, Department = "IT", Grade = 95 },
                new Student { Id = 6, Name = "Ahmed", Age = 24, Department = "CS", Grade = 70 }
            };

            // 1. Get all students with grades greater than 80
            
            var highGradeStudents = students.Where(s => s.Grade > 80);
            
            Console.WriteLine("Students with Grade > 80:");
            foreach (var student in highGradeStudents)
            {
                Console.WriteLine($"- {student.Name} ({student.Grade})");
            }
            Console.WriteLine();

            // 2. Print only student names
            
            var studentNames = students.Select(s => s.Name);
            
            Console.WriteLine("All Student Names:");
            foreach (var name in studentNames)
            {
                Console.WriteLine($"- {name}");
            }
            Console.WriteLine();

            // 3. Get the first student in CS department
           
            var firstCsStudent = students.FirstOrDefault(s => s.Department == "CS");
            
            Console.WriteLine("First student in CS department:");
            if (firstCsStudent != null)
            {
                Console.WriteLine($"- Name: {firstCsStudent.Name}, Age: {firstCsStudent.Age}");
            }
            Console.WriteLine();

            // 4. Sort students by grade descending
            
            var sortedStudents = students.OrderByDescending(s => s.Grade);
            
            Console.WriteLine("Students sorted by grade (Descending):");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine($"- {student.Name}: {student.Grade}");
            }
            Console.WriteLine();

            // 5. Calculate average grade
           
            double averageGrade = students.Average(s => s.Grade);
            Console.WriteLine($"Average Grade: {averageGrade:F1}"); 
            Console.WriteLine();

            // 6. Count students in IT department
            
            int itCount = students.Count(s => s.Department == "IT");
            Console.WriteLine($"Number of students in IT department: {itCount}");
            Console.WriteLine();

            // Bonus: Get highest grade student
        
            var topStudent = students.OrderByDescending(s => s.Grade).FirstOrDefault();
            
            Console.WriteLine("Top Student:");
            if (topStudent != null)
            {
                Console.WriteLine($"- Name: {topStudent.Name}, Grade: {topStudent.Grade}, Department: {topStudent.Department}");
            }
        }
    }
}