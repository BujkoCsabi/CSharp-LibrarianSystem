namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            while (true)
            {
                Console.Clear();
                Console.WriteLine(" --------------------------");
                Console.WriteLine("| LIBRARY OF THE PRESIDENT |");
                Console.WriteLine(" --------------------------");
                Console.WriteLine("\n");
                Console.WriteLine("Type in a number: ");
                Console.WriteLine("1. Add a book");
                Console.WriteLine("2. Remove a book");
                Console.WriteLine("3. Add a member");
                Console.WriteLine("4. Remove a member");
                Console.WriteLine("5. Borrow a book");
                Console.WriteLine("6. Return a book");
                Console.WriteLine("7. Search a book");
                Console.WriteLine("8. List all available books");
                Console.WriteLine("9. List all overdue loans");
                Console.WriteLine("A. Get member history");
                Console.WriteLine("B. Save current session into file");
                Console.WriteLine("C. Read a file");
                Console.WriteLine("0. Exit");

                string button = Console.ReadLine() ?? "";
                switch (button)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Enter ISBN: ");
                        if (int.TryParse(Console.ReadLine(), out int isbn))
                        {
                            Console.WriteLine("Enter title: ");
                            string title = Console.ReadLine() ?? "";
                            Console.WriteLine("Enter author: ");
                            string author = Console.ReadLine() ?? "";
                            Console.WriteLine("Enter genre: ");
                            string genre = Console.ReadLine() ?? "";
                            var books = new Book(library.GetBookCount() + 1, isbn, title, author, genre);
                            library.AddBook(books);
                        }
                        else Console.WriteLine("Invalid number");
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("Enter the book ISBN: ");
                        if (int.TryParse(Console.ReadLine(), out int delete)) library.RemoveBook(delete);
                        else Console.WriteLine("Invalid number");
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("Enter member name: ");
                        string membername = Console.ReadLine() ?? "";
                        Console.WriteLine("Enter Email address: ");
                        string email = Console.ReadLine() ?? "";
                        var members = new Member(library.GetMemberCount() + 1, membername, email, DateTime.Now);
                        library.AddMember(members);
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("Enter member number");
                        if (int.TryParse(Console.ReadLine(), out int deletemember)) library.RemoveMember(deletemember);
                        else Console.WriteLine("Invalid number");
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "5":
                        Console.Clear();
                        Console.WriteLine("Enter member number: ");
                        if (int.TryParse(Console.ReadLine(), out int borrowerid))
                        {
                            Console.WriteLine("Enter book ISBN: ");
                            if (int.TryParse(Console.ReadLine(), out int borrowedbook)) library.BorrowBook(borrowerid, borrowedbook);
                            else Console.WriteLine("Invalid number");
                        }
                        else Console.WriteLine("Invalid number");
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine("Enter loan number: ");
                        string returnid = Console.ReadLine() ?? "";
                        library.ReturnBook(returnid);
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "7":
                        Console.Clear();
                        Console.WriteLine("Enter title keyword: ");
                        string keyword = Console.ReadLine() ?? "";
                        var searchresult = library.SearchBooks(keyword);
                        foreach (var result in searchresult) Console.WriteLine(result);
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "8":
                        Console.Clear();
                        var getbooks = library.GetAvailableBooks();
                        foreach (var result in getbooks) Console.WriteLine(result);
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "9":
                        Console.Clear();
                        var getloans = library.GetOverdueLoans();
                        foreach (var result in getloans) Console.WriteLine(result);
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "A":
                    case "a":
                        Console.Clear();
                        Console.WriteLine("Enter member number: ");
                        if (int.TryParse(Console.ReadLine(), out int searchmember))
                        {
                            var getmembers = library.GetMemberHistory(searchmember);
                            foreach (var result in getmembers) Console.WriteLine(result);
                        }
                        else Console.WriteLine("Invalid number");
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();                       
                        break;
                    case "B":
                    case "b":
                        Console.Clear();
                        library.SaveFile();
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "C":
                    case "c":
                        Console.Clear();
                        Console.WriteLine("Which file? Type in 'books', 'members' or 'loans': ");
                        string loadfile = Console.ReadLine() ?? "";
                        if (loadfile == "books") library.LoadBookFile();
                        else if (loadfile == "members") library.LoadMemberFile();
                        else if (loadfile == "loans") library.LoadLoanFile();
                        else Console.WriteLine("Invalid command");
                        Console.WriteLine("\n");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid command");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadLine();
                        continue;
                }
            }
        }
    }
}
