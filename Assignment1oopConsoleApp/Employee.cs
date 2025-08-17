using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1oopConsoleApp
{
    public class Employee
    {
        #region Q1
        // 1.Design and implement a Class for the employees in a company:
        // Employee is identified by an ID, Name, security level, salary, hire date and Gender.





        #region Attributes
        private int id;
        private string name { get; set; }

        private SecurityLevel sl;

        private double salary;

        private HiringDate hiringDate;

        private Gender gender;

        #endregion

        #region Constructor
        public Employee()
        {
            hiringDate = new HiringDate();
        }
        #endregion

        #region Properties


        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return Name; }
            set { name = value; }
        }
        public SecurityLevel SL
        {
            get { return sl; }
            set { sl = value; }

        }

        public double Salary
        {
            get { return salary; }
            set { salary = value; }
        }

        public Gender Gender
        {
            get { return gender; }
            set { gender = value; }
        }
        public HiringDate HiringDate { get { return hiringDate; } set { hiringDate = value; } }
        #endregion


        #endregion

        #region q5
        //5.We want to provide the Employee Class to represent Employee data in a string Form (override ToString ()), display employee salary in a currency format. [ use String.Format Function]

        public override string ToString()
        {
            return string.Format($"Id : {id}\nName : {name}\nSecurityLevel: {sl}\nGender : {gender}\nSalary : {salary:C}\nHiringDate {hiringDate} ");
        }

        #endregion
        #region Create Array

        public static Employee[] CreateEmployee(int size)
        {
            if (size > 0)
            {
                Employee[] employees = new Employee[size];
                for (int i = 0; i < size; i++)
                {
                    employees[i] = new Employee();
                }
                return employees;
            }
            throw new ArgumentOutOfRangeException();

        }
        #endregion

        #region Insert Data Into Array

        public static void InsertData(Employee[] employee)
        {
            if (employee != null)
            {
                for (int i = 0; i < employee.Length; i++)
                {
                    Console.WriteLine($"Enter Data for employee number {i + 1}");
                    Console.WriteLine("=======================================");

                    bool flag;

                    do
                    {
                        Console.Write("ID: ");
                        flag = int.TryParse(Console.ReadLine(), out employee[i].id);
                    }
                    while (!flag);

                    do
                    {
                        Console.Write("Name: ");
                        employee[i].name = Console.ReadLine();
                    }
                    while (string.IsNullOrEmpty(employee[i].name));

                    do
                    {
                        Console.Write("Salary: ");
                        flag = double.TryParse(Console.ReadLine(), out employee[i].salary);
                    }
                    while (!flag);

                    int gender;
                    Console.WriteLine("1 For Male , 2 For Female");
                    do
                    {
                        Console.Write("Gender:");
                        flag = int.TryParse(Console.ReadLine(), out gender);
                    }
                    while (!(flag && Enum.IsDefined(typeof(Gender), gender)));
                    employee[i].gender = (Gender)gender;


                    int sl;
                    Console.WriteLine("1 For Guest , 2 For Developer , 4 For Secretary , 8 for DBA");
                    do
                    {
                        Console.Write("Security Level:");
                        flag = int.TryParse(Console.ReadLine(), out sl);
                    }
                    while (!(flag && Enum.IsDefined(typeof(SecurityLevel), sl)));
                    employee[i].sl = (SecurityLevel)sl;

                    Console.WriteLine("Hiring Date");
                    int day, month, year;

                    do
                    {
                        Console.Write("Day: ");
                        flag = int.TryParse(Console.ReadLine(), out day);
                    }
                    while (!flag);
                    employee[i].hiringDate.Day = day;

                    do
                    {
                        Console.Write("Month: ");
                        flag = int.TryParse(Console.ReadLine(), out month);
                    }
                    while (!flag);
                    employee[i].hiringDate.Month = month;

                    do
                    {
                        Console.Write("Year: ");
                        flag = int.TryParse(Console.ReadLine(), out year);
                    }
                    while (!flag);
                    employee[i].hiringDate.Year = year;



                }
            }
        }

        #endregion

        #region Print Array
        public static void PrintEmployees(Employee[] employees)
        {
            for (int i = 0; i < employees.Length; i++)
            {
                Console.WriteLine($"Data For employee number {i + 1}");
                Console.WriteLine("===================================");
                Console.WriteLine(employees[i]);
                Console.WriteLine("===================================");
            }
        }
        #endregion
    }
}
