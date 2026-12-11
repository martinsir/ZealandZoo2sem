using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages.Events
{
    public class EventOverviewModel : PageModel
    {
        // Repository used to retrieve events from the database
        private readonly EventRepo _eventRepo;

        // Stores the upcoming events that will be displayed on the page
        public List<Event> UpcomingEvents { get; set; } = new();

        // Determines whether events are displayed as a list
        public bool IsListView { get; private set; }

        // Dependency Injection provides the repository through the constructor
        public EventOverviewModel(EventRepo eventRepo)
        {

            _eventRepo = eventRepo;
        }
        // Runs when the user opens the page with a GET request
        public void OnGet(string? view)
        {
            // Determine the selected view mode
            IsListView = view == "list";

            UpcomingEvents = _eventRepo.GetUpcomingEvents();
        }

        // Runs when the Delete button on an event card is submitted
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

            _eventRepo.DeleteEvent(id);
            return RedirectToPage();
        }
    }
}
