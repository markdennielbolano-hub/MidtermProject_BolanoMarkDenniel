using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace MidtermProject
{
    public class Subject
    {
        public string SubjectName { get; set; }
        public string SubjectID { get; set; }
        public double Grade { get; set; }
    }

    public class Student
    {
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public DateTime Birthdate { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }

    class Program
    {
        // Using a standard .txt file
        private const string FileName = "student_records.txt";
        private static List<Student> studentList = new List<Student>();

        static void Main(string[] args)
        {
            LoadFromTextFile();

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

                if (choice == "1") { RegisterStudent(); }
                else if (choice == "2") { EnrollSubjects(); }
                else if (choice == "3") { EnterGrades(); }
                else if (choice == "4") { ShowGrades(); }
                else if (choice == "5") { isRunning = false; }
                else
                {
                    Console.WriteLine("Invalid choice. Press any key...");
                    Console.ReadKey();
                }
            }
        }

        static void RegisterStudent()
        {
            Student s = new Student();
            Console.WriteLine("\n--- Registration ---");

            s.FirstName = GetRequiredInput("First Name: ");
            s.MiddleInitial = GetRequiredInput("Middle Initial: ");
            s.LastName = GetRequiredInput("Last Name: ");

            // Birthdate & Age Calculation Logic
            bool validDate = false;
            while (validDate == false)
            {
                Console.Write("Birthdate (MM/DD/YYYY): ");
                string dateInput = Console.ReadLine();
                if (DateTime.TryParseExact(dateInput, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime bday) == true)
                {
                    s.Birthdate = bday;
                    // Calculate age
                    int age = DateTime.Now.Year - bday.Year;
                    if (bday > DateTime.Now.AddYears(-age)) age--;
                    s.Age = age;

                    Console.WriteLine($"Calculated Age: {s.Age}");
                    validDate = true;
                }
                else
                {
                    Console.WriteLine("Invalid format! Use MM/DD/YYYY (e.g., 05/21/2002).");
                }
            }

            s.Address = GetRequiredInput("Address: ");
            s.ContactNumber = GetRequiredInput("Contact Number: ");
            s.Course = GetRequiredInput("Course: ");
            s.Year = GetRequiredInput("Year: ");

            studentList.Add(s);
            SaveToTextFile();
            Console.WriteLine("\nStudent registered and saved! Press any key...");
            Console.ReadKey();
        }

        static void EnrollSubjects()
        {
            string searchName = GetRequiredInput("\nEnter Student Last Name to enroll: ");
            Student target = FindStudent(searchName);

            if (target != null)
            {
                Subject sub = new Subject();
                sub.SubjectName = GetRequiredInput("Subject Name: ");
                sub.SubjectID = GetRequiredInput("Subject ID: ");
                sub.Grade = 0;

                target.Subjects.Add(sub);
                SaveToTextFile();
                Console.WriteLine($"Enrolled {sub.SubjectName} for {target.FirstName}.");
            }
            else
            {
                Console.WriteLine("Error: Student not registered!");
            }
            Console.ReadKey();
        }

        static void EnterGrades()
        {
            string searchName = GetRequiredInput("\nEnter Student Last Name: ");
            Student target = FindStudent(searchName);

            if (target != null)
            {
                foreach (Subject sub in target.Subjects)
                {
                    bool valid = false;
                    while (valid == false)
                    {
                        Console.Write($"Enter grade for {sub.SubjectName}: ");
                        if (double.TryParse(Console.ReadLine(), out double g) == true)
                        {
                            sub.Grade = g;
                            valid = true;
                        }
                    }
                }
                SaveToTextFile();
                Console.WriteLine("Grades updated in text file.");
            }
            Console.ReadKey();
        }

        static void ShowGrades()
        {
            string searchName = GetRequiredInput("\nEnter Student Last Name: ");
            Student target = FindStudent(searchName);

            if (target != null)
            {
                Console.WriteLine($"\n{target.LastName}, {target.FirstName}, {target.Course}-{target.Year}");
                foreach (var sub in target.Subjects)
                {
                    Console.WriteLine($"{sub.SubjectName} ------- {sub.Grade}");
                }
            }
            Console.ReadKey();
        }

        // Helper to find student by last name
        static Student FindStudent(string lastName)
        {
            foreach (Student s in studentList)
            {
                if (s.LastName.ToLower() == lastName.ToLower()) return s;
            }
            return null;
        }

        static string GetRequiredInput(string prompt)
        {
            string input = "";
            while (input == "")
            {
                Console.Write(prompt);
                input = Console.ReadLine().Trim();
            }
            return input;
        }

        // TEXT FILE SAVING LOGIC (Using pipe delimiters '|')
        static void SaveToTextFile()
        {
            List<string> lines = new List<string>();
            foreach (Student s in studentList)
            {
                // Format: First|Middle|Last|Bday|Age|Address|Phone|Course|Year
                string studentData = $"{s.FirstName}|{s.MiddleInitial}|{s.LastName}|{s.Birthdate:MM/dd/yyyy}|{s.Age}|{s.Address}|{s.ContactNumber}|{s.Course}|{s.Year}";

                // Add subjects as a sub-string
                List<string> subList = new List<string>();
                foreach (var sub in s.Subjects)
                {
                    subList.Add($"{sub.SubjectName};{sub.SubjectID};{sub.Grade}");
                }
                string allSubjects = string.Join("#", subList);

                lines.Add($"{studentData}#SUBJECTS#{allSubjects}");
            }
            File.WriteAllLines(FileName, lines);
        }

        static void LoadFromTextFile()
        {
            if (File.Exists(FileName) == true)
            {
                string[] lines = File.ReadAllLines(FileName);
                foreach (string line in lines)
                {
                    string[] mainParts = line.Split("#SUBJECTS#");
                    string[] sData = mainParts[0].Split('|');

                    Student s = new Student
                    {
                        FirstName = sData[0],
                        MiddleInitial = sData[1],
                        LastName = sData[2],
                        Birthdate = DateTime.Parse(sData[3]),
                        Age = int.Parse(sData[4]),
                        Address = sData[5],
                        ContactNumber = sData[6],
                        Course = sData[7],
                        Year = sData[8]
                    };

                    if (mainParts.Length > 1 && mainParts[1] != "")
                    {
                        string[] subs = mainParts[1].Split('#');
                        foreach (string subEntry in subs)
                        {
                            string[] subData = subEntry.Split(';');
                            s.Subjects.Add(new Subject
                            {
                                SubjectName = subData[0],
                                SubjectID = subData[1],
                                Grade = double.Parse(subData[2])
                            });
                        }
                    }
                    studentList.Add(s);
                }
            }
        }
    }
}