using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages.Events
{
    public class EventDetailsModel : PageModel
    {
        private readonly EventRepo _eventRepo;

        //stores the selected event form the database
        public Event? SelectedEvent { get; set; }

        //dependency Injection provides the repositroy
        public EventDetailsModel(EventRepo eventRepo)
        {
            _eventRepo = eventRepo;
        }

        //retrives an event using its ID from the URL
        public IActionResult OnGet(int id)
        {
            SelectedEvent = _eventRepo.GetEventById(id);

            //return 404 if the event does not exist
            if (SelectedEvent == null)
            {
                return NotFound();
            }
            return Page();
        }

        // Deletes the event and goes back to the overview, since this page no longer has anything to show
        public IActionResult OnPostDelete(int id)
        {
            // Require the user to be authenticated
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            // Ensure that only Staff can delete events
            if (!User.IsInRole("Staff"))
            {
                return Forbid();
            }

            if (_eventRepo.DeleteEvent(id) == null)
            {
                return NotFound();
            }

            return RedirectToPage("/Events/EventOverview");
        }
    }
}
