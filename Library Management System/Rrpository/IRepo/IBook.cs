using Library_Management_System.DTO;
using Library_Management_System.Models;

namespace Library_Management_System.Rrpository.IRepo
{
    public interface IBook
    {
        List<Book> GetAllBooks();

         void AddBook (BookDto book); 
        void RemoveBook (int id );                                  
        void Update(BookDto book ,int id );



    }
}
