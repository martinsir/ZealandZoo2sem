using System;
using System.Linq;
using ZealandZooLib.model;


namespace ZealandZooLib.repo
{
    public class RegistrationRepo
    {
        private readonly ZealandProjectsContext _DBcontext;

        public RegistrationRepo(ZealandProjectsContext DBcontext)
        {
            _DBcontext = DBcontext;
        }

        //Adds a new registration to the database
        public Registration AddRegistration(Registration registration)
        {
            _DBcontext.Registrations.Add(registration);
            _DBcontext.SaveChanges();

            return registration;
        }

        //Checks wheater a user is already registed for an event
        public bool IsRegistered(int userId, int eventId)
        {
            return _DBcontext.Registrations.Any(r => r.UserId == userId && r.EventId == eventId);
        }
    }
}
