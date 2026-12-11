using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ZealandZooLib.model;


namespace ZealandZooLib.repo
{
    public enum RegistrationResult
    {
        Success,
        AlreadyRegistered,
        EventFull,
        EventNotFound
    }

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

        // Returns the number of registered participants for an event
        public int GetRegistrationCount(int eventId)
        {
            return _DBcontext.Registrations.Count(r =>
                r.EventId == eventId);
        }

        //registers a user while preventing duplicate registrations and overbooking 
        public RegistrationResult TryAddRegistration(int userId, int eventId)
        {
            //Begin a database transaction
            using var transaction = _DBcontext.Database.BeginTransaction();

            //Lock the event during registratrion 
            var selectedEvent = _DBcontext.Events.FromSqlInterpolated(

                $"SELECT * FROM dbo.[Event] WITH (UPDLOCK, HOLDLOCK) WHERE EventId ={eventId}")
                .AsNoTracking()
                .SingleOrDefault();

            if (selectedEvent == null)
            {
                return RegistrationResult.EventNotFound;
            }

            // Prevent dublicate registrations
            if (IsRegistered(userId, eventId))
            {
                return RegistrationResult.AlreadyRegistered;
            }

            //Check the event capacity
            int registeredCount = GetRegistrationCount(eventId);

            if (selectedEvent.MaxParticipants.HasValue && registeredCount >= selectedEvent.MaxParticipants.Value)
            {
                return RegistrationResult.EventFull;
            }

            //create the registration
            Registration registration = new Registration
            {
                UserId = userId,
                EventId = eventId,
                RegisteredAt = DateTime.Now
            };

            AddRegistration(registration);

            //complete the transacation
            transaction.Commit();

            return RegistrationResult.Success;

        }

        // Removes a user's registration from an event
        public bool RemoveRegistration(int userId, int eventId)
        {
            int deletedRows = _DBcontext.Registrations
                .Where(r => r.UserId == userId &&
                            r.EventId == eventId)
                .ExecuteDelete();

            return deletedRows > 0;
        }

        // Returns all registered participants for a specific event
        public List<Registration> GetRegistrationsByEventId(int eventId)
        {
            return _DBcontext.Registrations
                .AsNoTracking()
                .Include(r => r.User)
                .Where(r => r.EventId == eventId)
                .OrderBy(r => r.User.Name)
                .ToList();
        }
    }
}
