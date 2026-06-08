namespace Library
{
    public class Loan
    {
        public string LoanId { get; set; }
        public Book Book { get; set; }
        public Member Member { get; set; }
        public DateTime BorrowDate {  get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate {  get; set; }

        public Loan(string id, Book book, Member member)
        {
            this.LoanId = id;
            this.Book = book;
            this.Member = member;
            BorrowDate = DateTime.Now;
            DueDate = DateTime.Now.AddDays(14);
        }

        public bool IsOverdue() // => DueDate < DateTime.Today && !IsReturned();
        {
            if (DueDate < DateTime.Today && !IsReturned()) return true;
            else return false;
        }

        public bool IsReturned() // => ReturnDate != null;
        {
            if (ReturnDate != null) return true;
            else return false;
        }
    }
}
