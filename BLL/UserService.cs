using DAL;

namespace BLL
{
    public class UserService
    {
        private readonly UserRepository _repo;

        public UserService()
        {
            _repo = new UserRepository();
        }

        public bool Login(string username, string password)
        {
            return _repo.CheckLogin(username, password);
        }
    }
}
