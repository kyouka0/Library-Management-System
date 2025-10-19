using Library_Management_System.DTO;
using Library_Management_System.Models;

namespace Library_Management_System.Rrpository.IRepo
{
    public interface IUser
    {
         public void RemoveUsers(int id);
        public void UpdateUser(UserDto userDto,int id);
        public List<Addnewuserwithmembershipcard> GetAllUsers();
        public void Add_new_user_with_membership_card(Addnewuserwithmembershipcard card);
        public void Add_new_user_with_Book(AddnewuserwithBook user);


    }
}
