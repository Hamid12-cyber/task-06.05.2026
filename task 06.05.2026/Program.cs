using task_06._05._2026.Models;
using static task_06._05._2026.Models.Group;
using static task_06._05._2026.Models.Student;

namespace task_06._05._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Ali", "Aliyev", 1,Gender.Male);
            Student s2 = new Student("Leyla", "Mammadova",2, Gender.Female);
            Student s3 = new Student("Eli", "Huseynov ", 3, Gender.Male);
            
            Group aiasist = new Group("Pa302", GroupType.Online);

            aiasist.AddStudent(s1);
            aiasist.AddStudent(s2);
            
            aiasist.GetGroupInfo();
            aiasist.ShowStudents();

           aiasist.Search("Ali");
        }
    }
}
