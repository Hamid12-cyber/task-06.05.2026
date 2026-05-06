using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace task_06._05._2026.Models
{
    internal class Group
    {
        public static int _groupCount = 0;
        public int GroupID { get;  }
        public string GroupName { get; set; }
        public enum GroupType
        {
            Online = 1
            Offline = 2,
            Mixed = 3
        }
        private Student[] Students = new Student[0];
        public Group(string groupName, GroupType type)
        {
            _groupCount++;
            GroupID = _groupCount;
            GroupName = groupName;
            GroupType = type;
        }
        public void GetGroupInfo()
        {
            Console.WriteLine($"Group ID: {GroupID}, Name: {GroupName}, Type: {GroupType}, Student Count: {Students.Length}");
        }
        public Student GetStudent(int id)
        {
            foreach (var student in Students)
            {
                if (student.Id == id) 
                    return student;
            }
            return null;
        }
        public void AddStudent(Student student) 
        { 
            Array.Resize (ref Students, Students.Length + 1);
            Students[Students.Length-1] = student;
        }
        public void Search(string search)
        {
            search = search.ToLower();
            bool found = false;
            foreach (var s in Students)
            {
                if (s.Name.ToLower().Contains(search) || s.Surname.ToLower().Contains(search))
                {
                    s.GetInfo();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Axtarışa uyğun tələbə tapılmadı.");
        }
        public void RemoveStudent(int id)
        {
            int index = -1;
            for (int i = 0; i < Students.Length; i++)
            {
                if (Students[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                Student[] newArray = new Student[Students.Length - 1];
                for (int i = 0, j = 0; i < Students.Length; i++)
                {
                    if (i == index) continue;
                    newArray[j++] = Students[i];
                }
                Students = newArray;
                Console.WriteLine($"{id} ID-li tələbə silindi.");
            }
            else
            {
                Console.WriteLine("Tələbə tapılmadı.");
            }
        }
        public void ShowStudents()
        {
            if (Students.Length == 0) Console.WriteLine("Qrupda tələbə yoxdur.");
            foreach (var student in Students)
            {
                student.GetInfo();
            }
        }
}
