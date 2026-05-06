using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_06._05._2026.Models
{
    internal class Student
    {
        public static int Count = 0;
        private string _name;
        private string _surname;
        private int _id;
        public string Name 
        {
            get { return _name; } set { _name = value; }
        }
        public string Surname 
        {
            get { return _surname; } set { _surname = value; }
        }
        public int Id 
        {
            get { return _id; }
            
        }
        public enum Gender 
        {
            Male=1,
            Female=2,
            Other= 3
        }
        public Student (string name,string surname ,int id, Gender gender)
        {
            _name = name;
            _surname = surname;
            _id = id;
            Count++;
        }
        public void GetInfo()
        {
            Console.WriteLine($"Name: {Name} Surname: {Surname} Id: {Id} ");
        }
    }
}
