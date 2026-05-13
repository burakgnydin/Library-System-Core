// Senaryo =>  Bir kütüphanede çalışıyorsunuz ve kitaplar, dergiler ve gazeteler için bir otomasyon sistemine ihtiyacınız var.
// Bu sistemde öğeleri (kitap, dergi, gazete) kütüphaneye ekleyecek, öğrencilere ödünç verecek ve öğrenci bilgilerini saklayacaksınız.

using LibrarySystem_core.Abstracts;
using LibrarySystem_core.Bases;
using LibrarySystem_core.Concretes;
using LibrarySystem_core.Controllers;
using LibrarySystem_core.Interfaces;
using LibrarySystem_core.Validations;



Validation validation = new();
StudentController studentController = new();

var libraryController = new LibraryController<Library>();
var bookController = new LibraryController<Book>();
var magazineController = new LibraryController<Magazine>();
var newspaperController = new LibraryController<Newspaper>();

Book book1 = new("Calikusu");
Book book2 = new("Osman");
bookController.AddItem(book1);
bookController.AddItem(book2);

Magazine magazine1 = new("Tarih");
Magazine magazine2 = new("Sanat");
magazineController.AddItem(magazine1);
magazineController.AddItem(magazine2);

Newspaper newspaper1 = new("Sabah");
Newspaper newspaper2 = new("Aksam");
newspaperController.AddItem(newspaper1);
newspaperController.AddItem(newspaper2);

int enter;
do
{
    Console.WriteLine("Please enter an option\n" +
                "Press 1 to be a member\n" +
                "Press 2 to see library items\n" +
                "Press 3 to loan an item\n" +
                "Press 4 to extradite an item\n" +
                "Press 5 to see members\n" +
                "Press 0 to quit\n");
    enter = validation.CheckIntInput(Console.ReadLine());

    if (enter == 1)
    {
        Console.WriteLine("Please enter your name");
        string name = Console.ReadLine();
        Console.WriteLine("Please enter your ID");
        int id = validation.CheckIntInput(Console.ReadLine());

        studentController.AddStudent(new Student(name, id));
        Console.WriteLine($"Welcome to our library student {name}\n\n");
    }

    else if (enter == 2)
    {
        Console.WriteLine("Which items do you want to see?\n" +
                          "Press 1 to see Books\n" +
                          "Press 2 to see Magazines\n" +
                          "Press 3 to see Newspapers\n");
        int enter_ = validation.CheckIntInput(Console.ReadLine());

        if (enter_ == 1) bookController.DisplayAllItems();
        else if (enter_ == 2) magazineController.DisplayAllItems();
        else if (enter == 3) newspaperController.DisplayAllItems();
        else Console.WriteLine("Invalid input!!");
    }

    else if (enter == 3)
    {
        string name;
        Console.WriteLine("Please enter your ID");
        int id = validation.CheckIntInput(Console.ReadLine());

        Student student = studentController.GetStudent(id);

        Console.WriteLine("Which item do you want to loan?\n" +
                          "Press 1 to loan Book\n" +
                          "Press 2 to loan Magazine\n" +
                          "Press 3 to loan Newspaper\n");
        int enter_ = validation.CheckIntInput(Console.ReadLine());


        if (enter_ == 1)
        {
            bookController.DisplayAllItems();
            Console.WriteLine("Please enter the book name");
            name = Console.ReadLine();
            var item = bookController.GetItem(name);
            libraryController.LoanItem(student, item);
        }
        else if (enter_ == 2)
        {
            magazineController.DisplayAllItems();
            Console.WriteLine("Please enter the magazine name");
            name = Console.ReadLine();
            var item = magazineController.GetItem(name);
            libraryController.LoanItem(student, item);
        }
        else if (enter == 3)
        {
            newspaperController.DisplayAllItems();
            Console.WriteLine("Please enter the newspaper name");
            name = Console.ReadLine();
            var item = newspaperController.GetItem(name);
            libraryController.LoanItem(student, item);
        }
        else Console.WriteLine("Invalid input!!");    
    }

    else if (enter == 4)
    {
        string name;
        Console.WriteLine("Please enter your ID");
        int id = validation.CheckIntInput(Console.ReadLine());

        Student student = studentController.GetStudent(id);

        Console.WriteLine("Which item do you want to extradite?\n" +
                          "Press 1 to extradite Book\n" +
                          "Press 2 to extradite Magazine\n" +
                          "Press 3 to extradite Newspaper\n");
        int enter_ = validation.CheckIntInput(Console.ReadLine());


        if (enter_ == 1)
        {
            Console.WriteLine("Please enter the book name");
            name = Console.ReadLine();
            var item = bookController.GetItem(name);
            libraryController.ExtraditeItem(student, item);
        }
        else if (enter_ == 2)
        {
            Console.WriteLine("Please enter the magazine name");
            name = Console.ReadLine();
            var item = magazineController.GetItem(name);
            libraryController.ExtraditeItem(student, item);
        }
        else if (enter == 3)
        {
            Console.WriteLine("Please enter the newspaper name");
            name = Console.ReadLine();
            var item = newspaperController.GetItem(name);
            libraryController.ExtraditeItem(student, item);
        }
        else Console.WriteLine("Invalid input!!");
    }

    else if (enter == 5) studentController.DisplayAllStudents();


} while (enter != 0);