using LibrarySystem_core.Abstracts;
using static LibrarySystem_core.Types.ItemTypes;

namespace LibrarySystem_core.Concretes
{
    public class Magazine : Library
    {
        public Magazine(string name) : base(name, ItemType.Magazine)
        {
        }
    }
}
