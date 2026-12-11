using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages.Events
{
    [Authorize(Roles = "Staff")]
    public class ParticipantsModel : PageModel
    {
        private readonly EventRepo _eventRepo;
        private readonly RegistrationRepo _registrationRepo;

        public Event? SelectedEvent { get; private set; }

        public List<Registration> Registrations { get; private set; }
            = new List<Registration>();

        public ParticipantsModel(
            EventRepo eventRepo,
            RegistrationRepo registrationRepo)
        {
            _eventRepo = eventRepo;
            _registrationRepo = registrationRepo;
        }

        public IActionResult OnGet(int id)
        {
            // Retrieve the selected event
            SelectedEvent = _eventRepo.GetEventById(id);

            if (SelectedEvent == null)
            {
                return NotFound();
            }

            // Retrieve all registered participants
            Registrations =
                _registrationRepo.GetRegistrationsByEventId(id);

            return Page();
        }
    }
}