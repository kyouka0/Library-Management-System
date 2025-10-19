using Library_Management_System.Models;

namespace Library_Management_System.Rrpository.IRepo
{
    public interface IBorrow
    {
        void borrowBook (int  Userid,int Bookid);
        void ReturnBook(int Userid,int Bookid);
    }
}
