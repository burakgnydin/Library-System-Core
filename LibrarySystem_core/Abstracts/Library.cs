

using LibrarySystem_core.Interfaces;
using static LibrarySystem_core.Delegates.Handlers;
using static LibrarySystem_core.Types.ItemTypes;

namespace LibrarySystem_core.Abstracts
{
    public abstract class Library : ILibrary
    {
        protected Library(string name, ItemType itemType)
        {
            this.Name = name ?? throw new ArgumentNullException(nameof(name));
            this.ItemType = itemType;
            this.LoanStatu = false;
        }

        public event ListItems listItems = delegate { };
        public string Name { get; private set; } = string.Empty;   
        public ItemType ItemType { get; set; }
        public bool LoanStatu { get; set; }
        public DateTime? LoanDate { get; set; }
    }
}
