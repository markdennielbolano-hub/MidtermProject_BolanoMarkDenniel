using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MidtermProject
{
    // Class for Subject details
    public class Subject
    {
        public string SubjectName { get; set; }
        public string SubjectID { get; set; }
        public double Grade { get; set; }
    }

    // Class for Student details
    public class Student
    {
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public string Birthdate { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }

    class Program
    {
        private const string FileName = "students.json";
        private static List<Student> studentList = new List<Student>();

        static void Main(string[] args)
        {
            LoadFromFile();

            bool isRunning = true;
            while (isRunning == true)
            {
                Console.Clear();
                Console.WriteLine("=== MAIN MENU ===");
                Console.WriteLine("1. Register Student");
                Console.WriteLine("2. Enroll Student Subjects");
                Console.WriteLine("3. Enter Grades");
                Console.WriteLine("4. Show Grade");
                Console.WriteLine("5. EXIT");
                Console.Write("Selection: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    RegisterStudent();
                }
                else if (choice == "2")
                {
                    EnrollSubjects();
                }
                else if (choice == "3")
                {
                    EnterGrades();
                }
                else if (choice == "4")
                {
                    ShowGrades();
                }
                else if (choice == "5")
                {
                    isRunning = false;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Press any key to try again.");
                    Console.ReadKey();
                }
            }
        }

        static void RegisterStudent()
        {
            Student newStudent = new Student();

            Console.WriteLine("\n--- Registration ---");
            Console.Write("First Name: "); newStudent.FirstName = Console.ReadLine();
            Console.Write("Middle Initial: "); newStudent.MiddleInitial = Console.ReadLine();
            Console.Write("Last Name: "); newStudent.LastName = Console.ReadLine();
            Console.Write("Birthdate: "); newStudent.Birthdate = Console.ReadLine();
            Console.Write("Age: "); newStudent.Age = int.Parse(Console.ReadLine());
            Console.Write("Address: "); newStudent.Address = Console.ReadLine();
            Console.Write("Contact Number: "); newStudent.ContactNumber = Console.ReadLine();
            Console.Write("Course: "); newStudent.Course = Console.ReadLine();
            Console.Write("Year: "); newStudent.Year = Console.ReadLine();

            studentList.Add(newStudent);
            SaveToFile();

            Console.WriteLine("\nStudent saved to file. Press any key...");
            Console.ReadKey();
        }

        static void EnrollSubjects()
        {
            Console.Write("\nEnter Student Last Name to find: ");
            string searchName = Console.ReadLine();
            Student foundStudent = null;

            // Manual search loop instead of shorthand
            foreach (Student s in studentList)
            {
                if (s.LastName.ToLower() == searchName.ToLower())
                {
                    foundStudent = s;
                }
            }

            if (foundStudent != null)
            {
                Subject newSub = new Subject();
                Console.Write("Subject Name: "); newSub.SubjectName = Console.ReadLine();
                Console.Write("Subject ID: "); newSub.SubjectID = Console.ReadLine();
                newSub.Grade = 0; // Placeholder until grades are entered

                foundStudent.Subjects.Add(newSub);
                SaveToFile();
                Console.WriteLine("Subject added to student's record.");
            }
            else
            {
                Console.WriteLine("Error: Student is not registered. You cannot add subjects.");
            }
            Console.ReadKey();
        }

        static void EnterGrades()
        {
            Console.Write("\nEnter Student Last Name: ");
            string searchName = Console.ReadLine();
            Student target = null;

            foreach (Student s in studentList)
            {
                if (s.LastName.ToLower() == searchName.ToLower())
                {
                    target = s;
                }
            }

            if (target != null)
            {
                foreach (Subject sub in target.Subjects)
                {
                    Console.Write("Enter grade for " + sub.SubjectName + ": ");
                    sub.Grade = double.Parse(Console.ReadLine());
                }
                SaveToFile();
                Console.WriteLine("Grades saved to text file.");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
            Console.ReadKey();
        }

        static void ShowGrades()
        {
            Console.Write("\nEnter Student Last Name: ");
            string searchName = Console.ReadLine();
            Student target = null;

            foreach (Student s in studentList)
            {
                if (s.LastName.ToLower() == searchName.ToLower())
                {
                    target = s;
                }
            }

            if (target != null)
            {
                Console.WriteLine("\n" + target.LastName + ", " + target.FirstName + ", " + target.Course + "-" + target.Year);
                foreach (Subject sub in target.Subjects)
                {
                    Console.WriteLine(sub.SubjectName + " ------- " + sub.Grade);
                }
            }
            else
            {
                Console.WriteLine("Student record not found.");
            }
            Console.ReadKey();
        }

        static void SaveToFile()
        {
            // Serializing to JSON to meet the "JSON TXTON" requirement in the image
            string jsonString = JsonSerializer.Serialize(studentList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileName, jsonString);
        }

        static void LoadFromFile()
        {
            if (File.Exists(FileName) == true)
            {
                string jsonString = File.ReadAllText(FileName);
                studentList = JsonSerializer.Deserialize<List<Student>>(jsonString);
            }
        }
    }
}