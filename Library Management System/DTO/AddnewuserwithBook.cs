namespace Library_Management_System.DTO
{
    public class AddnewuserwithBook
    {
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public List<BookDto> Books { get; set; }

    }
}
