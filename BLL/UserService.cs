using POS.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.BLL
{
    public class UserService
    {
        private UserService _userRepo;
        public UserService()
        {
            _userRepo = new UserService();
        }
        public User AuthenticatedUser(string username,string password)
        {
            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new Exception("ten dang nhap, or mat khau khong duoc de trong!");
            }
            User user= _userRepo.GetUserByUsername(username);
            if (user == null)
            {
                return null;
            }
            if (password==user.PasswordHash)
            {
                return user;
            }
            else
            {
                return null;
            }
        }

        private User GetUserByUsername(string username)
        {
            throw new NotImplementedException();
        }
    }
}
