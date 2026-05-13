using LibrarySystem_core.Abstracts;
using static LibrarySystem_core.Types.ItemTypes;

namespace LibrarySystem_core.Concretes
{
    public class Newspaper : Library
    {
        public Newspaper(string name) : base(name, ItemType.Newspaper)
        {
        }
    }
}
