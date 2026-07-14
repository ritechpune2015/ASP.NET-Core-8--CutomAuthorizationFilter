using CutomAuthorizationFilter.ViewModel;

namespace CutomAuthorizationFilter.Repositories
{
    public interface IUser
    {
        Task<LoginResultVM> Login(LoginVM rec);
    }
}
