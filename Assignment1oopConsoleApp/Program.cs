using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Assignment1oopConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            #region q1
            //Create an enum called "WeekDays" with the days of the week(Monday to Sunday) as its members.Then, write a C# program that prints out all the days of the week using this enum.
            //foreach (var item in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region q2
            //2.Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" objects and populate it with data.Then, write a C# program to display the details of all the persons in the array

            //Person[] persons =
            //{
            //new Person("Ahmed", 20),
            //    new Person("Mohmaed", 21),
            //    new Person("Khaled", 22)
            //};

            //foreach (var person in persons)
            //{
            //    Console.WriteLine(person);
            //}
            #endregion
            #region q3
            //3.Create an enum called "Season" with the four seasons (Spring, Summer, Autumn, Winter) as its members. Write a C# program that takes a season name as input from the user and displays the corresponding month range for that season. Note range for seasons ( spring march to may , summer june to august , autumn September to November , winter December to February)
            //Console.WriteLine("enter season name");
            //string input = Console.ReadLine();
            //Season season;
            //if(Enum.TryParse(input,out season))
            //{
            //    switch (season)
            //    {
            //        case Season.Spring:
            //            Console.WriteLine("march to may");
            //            break;
            //        case Season.Summer:
            //            Console.WriteLine("june to augus");
            //            break;
            //        case Season.Autumn:
            //            Console.WriteLine("September to November");
            //            break;
            //        case Season.Winter:
            //            Console.WriteLine("December to February");
            //            break;
            //        default:
            //            Console.WriteLine("not valid");
            //            break;
            //    }
            //}
            //Console.WriteLine(season);
            #endregion
            #region q4
            //4.Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.
            //Create Variable from previous Enum to Add and Remove Permission from variable, check if specific Permission is existed inside variable
            //Permission permission = Permission.read;
            //Console.WriteLine(permission);
            //permission |= Permission.write;
            //Console.WriteLine(permission);
            //permission &=~Permission.write;
            //Console.WriteLine(permission);
            #endregion
            #region q5
            //5. Create an enum called "Colors" with the basic colors (Red, Green, Blue) as its members. Write a C# program that takes a color name as input from the user and displays a message indicating whether the input color is a primary color or not.
            //Console.WriteLine("enter color name");
            //string input= Console.ReadLine();
            //Colors color;
            //if(Enum.TryParse(input, out color)) {
            //    switch (color)
            //    {
            //        case Colors.Red:
            //            Console.WriteLine("primary color");
            //            break;
            //        case Colors.Green:
            //            Console.WriteLine("primary color");
            //            break;
            //        case  Colors.Blue:
            //            Console.WriteLine("primary color");
            //            break;
            //        default:
            //            Console.WriteLine("not valid");
            //            break;
            //    }
            //    }
            //Console.WriteLine(color);
            #endregion
            #region q6
            //6.Create a struct called "Point" to represent a 2D point with properties "X" and "Y".
              static Point CreatePoint()
            {
                Point p = new Point();
                Console.WriteLine("enter x");
                p.x  =int.Parse(Console.ReadLine());
                Console.WriteLine("enter y");
                p.y = int.Parse(Console.ReadLine());
                return p;
            }
            static double Distance(Point p1, Point p2)
            {

                return Math.Sqrt(Math.Pow(p1.x - p2.x, 2) + Math.Pow(p1.y - p2.y, 2)); 
            }
            Console.WriteLine("Enter p1:");
            Point p1 = CreatePoint();

            Console.WriteLine("Enter p2: ");
            Point p2 = CreatePoint();

            double distance = Distance(p1, p2);
            Console.WriteLine($"Distance = {distance}");
            #endregion
            #region q7
            //7. Create a struct called "Person" with properties "Name" and "Age". Write a C# program that takes details of 3 persons as input from the user and displays the name and age of the oldest person.

            //Person[] persons = new Person[3];
            //for (int i = 0; i < 3; i++)
            //{
            //    string name;
            //    do
            //    {
            //        Console.WriteLine($"Enter Name for person number {i + 1}");
            //        name = Console.ReadLine();
            //    }
            //    while (string.IsNullOrWhiteSpace(name));
            //    persons[i].name = name;

            //    int age;
            //    bool flag;
            //    do
            //    {
            //        Console.WriteLine($"Enter age for person number {i + 1}");
            //        flag = int.TryParse(Console.ReadLine(), out age);
            //    }
            //    while (!flag);
            //    persons[i].age = age;
            //}

            //Person oldest = persons[0];
            //for (int i = 0; i < 3; i++)
            //{
            //    if (oldest.age < persons[i].Age)
            //        oldest = persons[i];
            //}

            //Console.WriteLine(oldest);

            #endregion


            #region Part02 Encapsulation
            #region Question 06
            //6.Create an array of Employees with size three a DBA, Guest and the third one is security officer who have full permissions. (Employee [] EmpArr;)
            Employee[] employees = Employee.CreateEmployee(3);
            Employee.InsertData(employees);
            Console.Clear();
            Employee.PrintEmployees(employees);
            #endregion
            #endregion
        }
    }
}
