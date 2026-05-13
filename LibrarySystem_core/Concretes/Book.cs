using LibrarySystem_core.Abstracts;
using static LibrarySystem_core.Types.ItemTypes;

namespace LibrarySystem_core.Concretes
{
    public class Book : Library
    {
        public Book(string name) : base(name, ItemType.Book)
        {
        }
    }
}
