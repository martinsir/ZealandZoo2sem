using ZealandZooLib.model;


namespace ZealandZooLib.repo
{
    public class UserRepo
    {
        private readonly ZealandProjectsContext _DBcontext;


        public UserRepo(ZealandProjectsContext DBcontext)
        {
            _DBcontext = DBcontext;
        }

        //retrive a user from the database using their email

        public User? GetUserByEmail(string email)
        {
            return _DBcontext.Users
                .FirstOrDefault(u => u.Email == email);
        }
    }
}
