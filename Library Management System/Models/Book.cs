namespace Library_Management_System.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public List<User> Users { get; set; } = new List<User>();
    }
}
