using Library_Management_System.AppDb;
using Library_Management_System.Models;
using Library_Management_System.Rrpository.IRepo;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Rrpository.ClassRepo
{
    public class BorrowRepo : IBorrow
    {
        private readonly AppDbcontext _db;
        public BorrowRepo(AppDbcontext borrow)
        {
            _db = borrow;
        }
        public void borrowBook(int Userid, int Bookid)
        {
            var user = _db.Users.Include(u=> u.BorrowedBooks).FirstOrDefault(u=> u.UserId == Userid);

          var book  = _db.Books.Find(Bookid);
            user.BorrowedBooks.Add(book);
            _db.SaveChanges();
        }

        public void ReturnBook(int Userid, int Bookid)
        {
            var user = _db.Users.Include(u => u.BorrowedBooks).FirstOrDefault(u => u.UserId == Userid);
            var book = _db.Books.Find(Bookid);
            user.BorrowedBooks.Remove(book);
            _db.SaveChanges();
        }
    }
}
