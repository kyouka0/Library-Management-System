using Library_Management_System.Models;

namespace Library_Management_System.DTO
{
    public class Addnewuserwithmembershipcard
    {
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public MembershipCardDto MembershipCard { get; set; }
    }
}
