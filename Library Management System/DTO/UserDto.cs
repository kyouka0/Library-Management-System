using Library_Management_System.Models;

namespace Library_Management_System.DTO
{
    public class UserDto
    {
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public MembershipCard MembershipCard { get; set; }
        public List<Book> BorrowedBooks { get; set; }


    }
}
