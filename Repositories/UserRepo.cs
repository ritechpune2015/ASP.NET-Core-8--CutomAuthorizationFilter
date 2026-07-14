using CutomAuthorizationFilter.Models;
using CutomAuthorizationFilter.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace CutomAuthorizationFilter.Repositories
{
    public class UserRepo : IUser
    {
        CompanyContext cc;
        public UserRepo(CompanyContext cc)
        {
            this.cc = cc;
        }
        public async Task<LoginResultVM> Login(LoginVM rec)
        {
            var res = await this.cc.Users.SingleOrDefaultAsync(p=>p.EmailID== rec.EmailID && p.Password == rec.Password);

            LoginResultVM loginResult=new LoginResultVM();

            if (res != null)
            {
                loginResult.IsSuccess = true;
                loginResult.Message = "Logged In Successfully!";
                loginResult.LoggedInUserName = res.FullName;
                loginResult.LoggedInUserID = res.UserID;
            }
            else
            {
              loginResult.IsSuccess = false;
              loginResult.Message = "Invalid Email ID or Password!";
            }
            return loginResult;
        }
    }
}
