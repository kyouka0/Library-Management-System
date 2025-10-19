using Library_Management_System.AppDb;
using Library_Management_System.DTO;
using Library_Management_System.Models;
using Library_Management_System.Rrpository.IRepo;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Rrpository.ClassRepo
{
    public class UserRepo : IUser
    {
        private readonly AppDbcontext _db;
        public UserRepo(AppDbcontext db)
        {
            _db = db;
        }

        public void Add_new_user_with_Book(AddnewuserwithBook userr)
        {
            User user = new User()
            {

                UserName = userr.UserName,
                UserEmail = userr.UserEmail,
                BorrowedBooks = userr.Books.Select(b => new Book
                {
                    Title = b.Title,
                    Author = b.Author,

                }).ToList(),

            };

        }

        public void Add_new_user_with_membership_card(Addnewuserwithmembershipcard card)
        {
            User user = new User
            {
                UserName = card.UserName,
                UserEmail = card.UserEmail,
                MembershipCard = new MembershipCard
                {
                    CardNumber = card.MembershipCard.CardNumber,
                    ExpiryDate = card.MembershipCard.ExpiryDate,
                }
            };
            _db.Users.Add(user);                                        
            _db.SaveChanges();

        }

        public List<Addnewuserwithmembershipcard> GetAllUsers()
        {
            var user = _db.Users.Include(x => x.MembershipCard)
                 .Select(x => new Addnewuserwithmembershipcard
                 {
                     UserEmail = x.UserEmail,
                     UserName = x.UserName,
                     MembershipCard = new MembershipCardDto
                     {
                         CardNumber = x.MembershipCard.CardNumber,
                         ExpiryDate = x.MembershipCard.ExpiryDate,
                     }
                 }).ToList();
            return user;
        }

        public UserDto GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void RemoveUsers(int id)
        {
            var p = _db.Users.Find(id);
            if (p != null)
            {
                _db.Users.Remove(p);
                _db.SaveChanges();
            }
        }

        public void UpdateUser(UserDto userDto, int id)
        {
            var user = _db.Users.Include(x=> x.MembershipCard).FirstOrDefault(x=>x.UserId == id);
            if (user != null)
            {
               user.UserEmail = userDto.UserEmail;
                user.UserName = userDto.UserName;
                user.MembershipCard.CardNumber = userDto.MembershipCard.CardNumber;
                user.MembershipCard.ExpiryDate = userDto.MembershipCard.ExpiryDate;

            }
            _db.SaveChanges();
        }

    }
}
