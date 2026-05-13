
using LibrarySystem_core.Abstracts;
using LibrarySystem_core.Bases;
using LibrarySystem_core.Concretes;
using LibrarySystem_core.Interfaces;
using LibrarySystem_core.Types;
using System.Collections;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Xml;
using static LibrarySystem_core.Types.ItemTypes;

namespace LibrarySystem_core.Controllers
{
    public class LibraryController<T> : IEnumerable<T> where T : Library
    {
        private readonly List<T> libraryItems_ = new List<T>();

        public void AddItem(T item)
        {
            libraryItems_.Add(item);
        }
        public void LoanItem(Student student, T item)
        {
            student.LoanedItems.Add(item.Name);
            item.LoanDate = DateTime.Now;
            item.LoanStatu = true;
            Console.WriteLine($"{item.Name} is loaned by student ID {student.Id}\n");
        }

        public void ExtraditeItem(Student student, T item)
        {
            student.LoanedItems.Remove(item.Name);
            item.LoanDate = null;
            item.LoanStatu = false;
            Console.WriteLine($"{item.Name} is extradited by student ID {student.Id}\n");
        }

        public void DisplayAllItems()
        {
            
            foreach (var item in libraryItems_)
            {
                Console.WriteLine(item.Name);
                Console.WriteLine(item.LoanStatu == true ? $"{item.Name} is not available now. Loaned on {item.LoanDate}" : $"{item.Name} is available now");

                Console.WriteLine("\n");
            }
        }

        public T GetItem(string name)
        {
            foreach(var item in libraryItems_)
            {
                if (item.Name == name) return item;
            }
            throw new Exception("Could not find the item!!");
        }

        public IEnumerator<T> GetEnumerator()
        {
            return libraryItems_.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return libraryItems_.GetEnumerator();
        }
    }
}
