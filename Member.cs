namespace Library
{
    public class Member
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime JoinDate { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();

        public Member(int id, string name, string email, DateTime joindate)
        {
            this.Id = id;
            this.Name = name;
            this.Email = email;
            this.JoinDate = joindate;
        }

        public override string ToString()
        {
            string list = string.Join("\n", Loans.Select(l => l.ToString()));
            return $"{Id}. {Name} ({Email}):\n{list}";
        }
    }
}
