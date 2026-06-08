using System.Text.Json;

namespace Library
{
    public class Library
    {
        private List<Book> Books = new List<Book>();
        private List<Member> Members = new List<Member>();
        private List<Loan> Loans = new List<Loan>();

        public int GetBookCount() => Books.Count;
        public int GetMemberCount() => Members.Count;

        // 1
        public void AddBook(Book book)
        {
            Books.Add(book);
            Console.WriteLine($"'{book.Title}' successfully added");
        }

        // 2
        public void RemoveBook(int id)
        {
            var book = Books.FirstOrDefault(b => b.ISBN == id);
            if (book != null) 
            { 
                Books.Remove(book);
                Console.WriteLine($"'{book.Title}' successfully removed");
            }
            else Console.WriteLine("Book not found");
        }

        // 3
        public void AddMember(Member member)
        {
            Members.Add(member);
            Console.WriteLine("New member added");
        }

        // 4
        public void RemoveMember(int id)
        {
            var member = Members.FirstOrDefault(m => m.Id == id);
            if (member  != null)
            {
                Members.Remove(member);
                Console.WriteLine($"'{member.Name}' successfully removed");
            }
            else Console.WriteLine("Member not found");
        }

        // 5
        public void BorrowBook(int memberId, int bookId)
        {
            string loanId = (Loans.Count + 1).ToString();

            var book = Books.FirstOrDefault(b => b.ISBN == bookId);
            var member = Members.FirstOrDefault(m => m.Id == memberId);

            if (book != null && member != null)
            {
                if (book.IsAvailable == true)
                {
                    var loan = new Loan(loanId, book, member);

                    Loans.Add(loan);
                    member.Loans.Add(loan);
                    book.IsAvailable = false;
                    Console.WriteLine($"'{book.Title}' borrowed");
                }
                else Console.WriteLine($"{book.Title} is already borrowed");
            }
            else if (book == null) Console.WriteLine("Book not found");
            else if (member == null) Console.WriteLine("Member not found");
            else Console.WriteLine("Invalid entry");
        }

        // 6
        public void ReturnBook(string loanId)
        {
            var loan = Loans.FirstOrDefault(l => l.LoanId == loanId);            
            if (loan != null )
            {
                if (loan.ReturnDate == null)
                {
                    var book = loan.Book;
                    loan.ReturnDate = DateTime.Now;
                    book.IsAvailable = true;
                    Console.WriteLine($"'{book.Title}' returned");
                }
                else Console.WriteLine($"'{loan.Book}' is already returned");
            }
            else Console.WriteLine("Book not found or loan does not exists");
        }

        // 7
        public List<Book> SearchBooks(string query)
        {
            //var books = Books.Where(b => b.Title == query);
            var books = Books.Where(b => b.Title.Contains(query.ToLower()));
            return books.ToList();
        }

        // 8
        public List<Book> GetAvailableBooks()
        {
            var books = Books.Where(b => b.IsAvailable);
            return books.ToList();
        }

        // 9
        public List<Loan> GetOverdueLoans()
        {
            var loans = Loans.Where(l => l.ReturnDate == null && l.DueDate < DateTime.Now);
            return loans.ToList();
        }

        // 10
        public List<Loan> GetMemberHistory(int memberId)
        {
            var member = Members.FirstOrDefault(m => m.Id == memberId);
            if (member != null) return member.Loans.ToList();
            else Console.WriteLine("Member not found");
            return new List<Loan>();
        }

        // 11
        public void SaveFile()
        {
            File.WriteAllText("books.json", JsonSerializer.Serialize(Books));
            File.WriteAllText("members.json", JsonSerializer.Serialize(Members));
            File.WriteAllText("loans.json", JsonSerializer.Serialize(Loans));
            Console.WriteLine("Files saved successfully");
        }

        // 12 I.
        public void LoadBookFile()
        {
            if (File.Exists("books.json"))
            {
                string json = File.ReadAllText("books.json");
                Books = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
            }
            else Console.WriteLine("No such file exists");
        }

        // 12 II.
        public void LoadMemberFile()
        {
            if (File.Exists("members.json"))
            {
                string json = File.ReadAllText("members.json");
                Members = JsonSerializer.Deserialize<List<Member>>(json) ?? new List<Member>();
            }
            else Console.WriteLine("No such file exists");
        }

        // 12 III.
        public void LoadLoanFile()
        {
            if (File.Exists("loans.json"))
            {
                string json = File.ReadAllText("loans.json");
                Loans = JsonSerializer.Deserialize<List<Loan>>(json) ?? new List<Loan>();
            }
            else Console.WriteLine("No such file exists");
        }
    }
}
