using System;
using Abstraction.Models;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Create User ===");
        Console.Write("Fullname: ");
        string fullName = Console.ReadLine();

        Console.Write("Email: ");
        string email = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        User user = new User(email, password, fullName);

        Console.WriteLine("User created successfully!\n");

        while (true)
        {
            Console.WriteLine("=== Main Menu ===");
            Console.WriteLine("1. Show info");
            Console.WriteLine("2. Create new group");
            Console.WriteLine("0. Quit");
            Console.Write("Select: ");
            string choice = Console.ReadLine();

            if (choice == "0")
                break;

            else if (choice == "1")
            {
                user.ShowInfo();
            }

            else if (choice == "2")
            {
                Console.Write("\nEnter Group No (e.g. AB123): ");
                string groupNo = Console.ReadLine();

                Console.Write("Enter student limit (5-18): ");
                int limit = Convert.ToInt32(Console.ReadLine());

                Group group = new Group(groupNo, limit);


                while (true)
                {
                    Console.WriteLine("=== Group Menu ===");
                    Console.WriteLine("1. Show all students");
                    Console.WriteLine("2. Get student by id");
                    Console.WriteLine("3. Add student");
                    Console.WriteLine("0. Quit");
                    Console.Write("Select: ");
                    string subChoice = Console.ReadLine();

                    if (subChoice == "0")
                        break;

                    else if (subChoice == "1")
                    {
                        var students = group.GetAllStudents();
                        if (students.Length == 0)
                            Console.WriteLine("No students in this group yet.");
                        else
                        {
                            foreach (var st in students)
                                st.ShowInfo();
                        }
                    }

                    else if (subChoice == "2")
                    {
                        Console.Write("Enter student ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        var student = group.GetStudent(id);

                        if (student != null)
                            student.ShowInfo();
                        else
                            Console.WriteLine("Student not found!");
                    }

                    else if (subChoice == "3")
                    {
                        Console.Write("Fullname: ");
                        string stFullname = Console.ReadLine();

                        Console.Write("Point: ");
                        double point = Convert.ToDouble(Console.ReadLine());

                        Student student = new Student(stFullname, point);
                        group.AddStudent(student);
                    }

                    else
                    {
                        Console.WriteLine("Invalid option!");
                    }

                    Console.WriteLine();
                }
            }

            else
            {
                Console.WriteLine("Invalid choice!\n");
            }
        }

        Console.WriteLine("\nProgram ended. Goodbye!");
    }
}
