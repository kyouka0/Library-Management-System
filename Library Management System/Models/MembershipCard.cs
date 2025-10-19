namespace Library_Management_System.Models
{
    public class MembershipCard
    {
        public int Id { get; set; }
        public string CardNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public User User { get; set; }
        public int UserId { get; set; }
    }
}
