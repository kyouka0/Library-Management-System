namespace Library_Management_System.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public MembershipCard MembershipCard { get; set; }
        public List<Book > BorrowedBooks { get; set; }
    }
}
