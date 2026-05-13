

using LibrarySystem_core.Types;
using static LibrarySystem_core.Delegates.Handlers;
using static LibrarySystem_core.Types.ItemTypes;

namespace LibrarySystem_core.Interfaces
{
    public interface ILibrary
    {
        event ListItems listItems;
        string Name { get; }
        ItemType ItemType { get; }
        bool LoanStatu {  get; }
        DateTime? LoanDate { get; }
    }
}
