using LibrarySystem_core.Abstracts;
using LibrarySystem_core.Interfaces;

namespace LibrarySystem_core.Bases
{
    public class Student
    {
        public Student(string name, int id)
        {
            this.Name = name;
            this.Id = id;
        }
        public string Name { get; private set; } = string.Empty;
        public int Id { get; private set; }
        public List<string> LoanedItems { get; set; } = [];       
    }
}
