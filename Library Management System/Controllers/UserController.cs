using Library_Management_System.DTO;
using Library_Management_System.Rrpository.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _user;
        public UserController(IUser user)
        {
            _user = user;
        }
        [HttpGet]
        public IActionResult Getall()
        {
            var u = _user.GetAllUsers().ToList();
            return Ok(u);
        }
        [HttpPost("AdduserwithMemebershipcard")]
        public IActionResult AdduserWith(Addnewuserwithmembershipcard userDto)
        {
            _user.Add_new_user_with_membership_card(userDto);
            return Ok();
        }
        [HttpPost("AddUserWithBook")]
        public IActionResult AddUserWithb(AddnewuserwithBook userDto)
        {
            _user.Add_new_user_with_Book(userDto);
            return Ok();
        }
     
        [HttpDelete]
        public IActionResult DeleteUser(int id)
        { 
            _user.RemoveUsers(id);
            return Ok();
        
        }
        [HttpPut]
        public IActionResult UpdateUser(UserDto userDto, int id)
        {
            _user.UpdateUser(userDto, id);
            return Ok();
        }
    }
}
