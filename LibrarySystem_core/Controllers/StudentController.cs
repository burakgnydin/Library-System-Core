using LibrarySystem_core.Abstracts;
using LibrarySystem_core.Bases;
using LibrarySystem_core.Interfaces;
using System.Collections;
using System.ComponentModel.Design;

namespace LibrarySystem_core.Controllers
{
    public class StudentController : IStudentAction, IEnumerable<Student>
    {
        private readonly List<Student> students = new();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void DisplayAllStudents()
        {
            foreach (var item in students)
            {
                Console.WriteLine(item.Name);
                Console.WriteLine(item.Id);
                Console.WriteLine(item.LoanedItems);
                Console.WriteLine("\n");
            }
        }

        public Student GetStudent(int id)
        {
            foreach (var item in students)
            {
                if (item.Id == id) return item;
            }
            throw new Exception("Could not find the student!!");
        }

        public IEnumerator<Student> GetEnumerator()
        {
            return students.GetEnumerator();    
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return students.GetEnumerator();
        }
    }
}
