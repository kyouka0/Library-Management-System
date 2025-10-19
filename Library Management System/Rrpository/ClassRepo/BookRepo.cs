using Library_Management_System.AppDb;
using Library_Management_System.DTO;
using Library_Management_System.Models;
using Library_Management_System.Rrpository.IRepo;

namespace Library_Management_System.Rrpository.ClassRepo
{
    public class BookRepo : IBook
    {
        private readonly AppDbcontext _db;
        public BookRepo(AppDbcontext db)
        {

            _db = db;
        }
        public void AddBook(BookDto book)
        {
            Book book1 = new Book()
            {
                Author = book.Author,
                Title = book.Title,
            };
            _db.Books.Add(book1);
            _db.SaveChanges();
        }

        public List<Book> GetAllBooks()
        {
           return _db.Books.ToList();
        }

        public void RemoveBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book != null)
            {
                _db.Books.Remove(book);
                _db.SaveChanges();
            }
        }

        public void Update(BookDto book, int id)
        {
            var p = _db.Books.Find(id);
            if (p != null)
            {
                p.Author = book.Author;
                p.Title = book.Title;
                _db.Books.Update(p);
                _db.SaveChanges();
            }
        }
    }
}
