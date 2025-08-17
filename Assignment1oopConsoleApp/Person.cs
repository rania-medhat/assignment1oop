using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1oopConsoleApp
{
    internal struct Person
    {
        public string name { get; set; }
        public int age { get; set; }
    

    public Person(string _name,int _age)
        {
            name = _name;
            age = _age;
        }
        public override string ToString()
        {
            return $"name:{name}/n age:{age}";
        }
    }
}