
using LibrarySystem_core.Abstracts;
using LibrarySystem_core.Bases;

namespace LibrarySystem_core.Interfaces
{
    public interface IStudentAction
    {
        void AddStudent(Student student);  
        void DisplayAllStudents();
        Student GetStudent(int id);
    }
}
