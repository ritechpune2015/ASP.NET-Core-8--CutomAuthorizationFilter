using System.Reflection.Metadata.Ecma335;

namespace CutomAuthorizationFilter.ViewModel
{
    public class LoginResultVM
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string LoggedInUserName { get; set; }
        public Int64 LoggedInUserID { get; set; }
    }
}
