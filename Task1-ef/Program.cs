using System;
using System.Collections.Generic;
using System.Linq;

namespace Task1_ef
{
    internal class Program
    {
        private static List<Student> students = StudentData.GetStudents();

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                PrintMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SearchStudent();
                        break;
                    case "2":
                        part2();
                        break;
                    case "3":
                        DisplayTopStudents();
                        break;
                    case "4":
                        DisplayStudentsByPage();
                        break;
                    case "5":
                        DisplayStudentsByDepartment();
                        break;
                    case "6":
                        ProjectNameDepartmentPercentageDemo();
                        break;
                    case "7":
                        DisplayDistinctSkillsDemo();
                        break;
                    case "8":
                        DisplayStudentStatistics();
                        break;

                    case "9":
                        DisplayPassedStudents();
                        break;

                    case "10":
                        AdvancedSearchByDepartmentDemo();
                        break;

                    case "11":
                        SearchBySkill();
                        break;

                    case "12":
                        exit = true;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }



        }
        private static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine("===== Student Management System =====\n");
            Console.WriteLine("1. Search for a student");
            Console.WriteLine("2. Filter students");
            Console.WriteLine("3. Display top students");
            Console.WriteLine("4. Display students by page");
            Console.WriteLine("5. Display students by department");
            Console.WriteLine("6. Display Name, Department and Percentage");
            Console.WriteLine("7. Display all distinct skills");
            Console.WriteLine("8. Display student statistics");
            Console.WriteLine("9. Display all passed students");
            Console.WriteLine("10. Search students by department");
            Console.WriteLine("11. Search students by skill");
            Console.WriteLine("12. Exit");

            Console.Write("\nEnter your choice: ");

        }
        private static void SearchStudent()
        {
            Console.WriteLine("------------");
            string name = "Ahmed Ali";
            var result = students.FirstOrDefault(s => s.Name == name);
            if (result != null)
            {
                Console.WriteLine("student found!");
                Console.WriteLine($"ID:{result.Id}");
                Console.WriteLine($"Name:{result.Name}");
                Console.WriteLine($"Department:{result.Department}");
                Console.WriteLine($"Age:{result.Age}");
                Console.WriteLine($"Percentage:{result.Percentage}%");
            }
            else
            {
                Console.WriteLine("Student not found");
            }
            Console.WriteLine();

        }

        private static void part2()
        {
            Console.WriteLine("------------");
            var result2 = students.Where(s => s.Percentage > 85).OrderByDescending(s => s.Percentage);
            foreach (var s in result2)
            {
                Console.WriteLine($"{s.Name}-{s.Percentage}");
            }
            Console.WriteLine();

            var rasult3 = students.Where(s => s.Department == "Computer Science").ToList();
            foreach (var s in rasult3)
            {
                Console.WriteLine(s.Name);
            }
            Console.WriteLine();

            var result4 = students.Where(s => s.Percentage >= 80 && s.Percentage <= 90).ToList();
            foreach (var s in result4)
                Console.WriteLine($"{s.Name}-{s.Percentage}%");
            Console.WriteLine();

        }
        
        private static void DisplayTopStudents()
        {
            Console.WriteLine("------------");
            int n = 3;
            var result5 = students.OrderByDescending(s => s.Percentage).Take(n).ToList();

            foreach (var s in result5)
            {
                Console.WriteLine($"{s.Name}-{s.Percentage}");
            }
            Console.WriteLine();


        }
        private static void DisplayStudentsByPage()
        {
            Console.WriteLine("------------");
            int pageSize = 3;
            int pageNum = 2;

            var page = students.Skip((pageNum - 1) * pageSize).Take(pageSize).ToList();
            foreach (var s in page)
                Console.WriteLine($"{s.Name}-{s.Department}-{s.Percentage}%");
            Console.WriteLine();


        }
        private static void DisplayStudentsByDepartment()
        {
            Console.WriteLine("------------");
            var result6 = students.GroupBy(s => s.Department);
            foreach (var s in result6)
            {
                Console.WriteLine(s.Key);
                Console.WriteLine(s.Count());
                Console.WriteLine(s.Average(s => s.Percentage));
            }
            Console.WriteLine();

        }
        private static void ProjectNameDepartmentPercentageDemo()
        {
            Console.WriteLine("------------");
            var result7 = students.Select(s => new { s.Name, s.Department, s.Percentage });
            foreach (var s in result7)
            {
                Console.WriteLine($"{s.Name}-{s.Department}-{s.Percentage}");

            }
            Console.WriteLine();

        }
        private static void DisplayDistinctSkillsDemo()
        {
            Console.WriteLine("------------");
            var result8 = students.SelectMany(s => s.Skills).Distinct();
            foreach (var s in result8)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine();

        }
        private static void DisplayStudentStatistics()
        {
            Console.WriteLine("------------");
            int total = students.Count();
            double avg = students.Average(s => s.Percentage);
            double highest = students.Max(s => s.Percentage);
            double lowest = students.Min(s => s.Percentage);
            var topStudent = students.MaxBy(s => s.Percentage);
            var bottomStudent = students.MinBy(s => s.Percentage);


            Console.WriteLine($"Total Students: {total}");
            Console.WriteLine($"Average Percentage: {avg:F2}%");
            Console.WriteLine($"Highest Percentage: {highest}%");
            Console.WriteLine($"Lowest Percentage: {lowest}%");
            Console.WriteLine($"Top Student: {topStudent?.Name}");
            Console.WriteLine($"Bottom Student: {bottomStudent?.Name}");

            Console.WriteLine();


        }
        private static void DisplayPassedStudents()
        {
            Console.WriteLine("------------");
            var result10 = students.Where(s => s.Percentage >= 60).ToList();
            foreach (var s in result10)
            {
                Console.WriteLine($"Name{s.Name}-{s.Percentage}");
            }
            Console.WriteLine($"total passed students:{result10.Count}");

            bool allpassed = students.All(s => s.Percentage >= 60);
            bool greater = students.Any(s => s.Percentage > 95);

            Console.WriteLine($"are all passed {allpassed}");
            Console.WriteLine($"is there any student with percentage>95{greater}");

            Console.WriteLine();


        }
        private static void AdvancedSearchByDepartmentDemo()
        {
            Console.WriteLine("------------");
            string department = "Computer Science";
            var rasult11 = students.Where(s => s.Department == department).OrderByDescending(s => s.Percentage);
            foreach (var s in rasult11)
            {
                Console.WriteLine($"{s.Name}-{s.Percentage}");
            }
            Console.WriteLine();

        }
        private static void SearchBySkill()
        {
            Console.WriteLine("------------"); ;
            string skill = "C#";
            var result12 = students.Where(s => s.Skills.Any(sk => sk == skill));
            foreach (var s in result12)
                Console.WriteLine(s.Name);
            Console.WriteLine();

        }

    }
}






