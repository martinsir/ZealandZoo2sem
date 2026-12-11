using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages.Events
{
    public class EventDetailsModel : PageModel
    {
        private readonly EventRepo _eventRepo;

        private readonly RegistrationRepo _registrationRepo;

        // Indicates whether the current user is registered
        public bool IsRegistered { get; set; }

        //stores the selected event form the database
        public Event? SelectedEvent { get; set; }

        // Dependency Injection provides the repositories
        public EventDetailsModel(
            EventRepo eventRepo,
            RegistrationRepo registrationRepo)
        {
            _eventRepo = eventRepo;
            _registrationRepo = registrationRepo;
        }

        //retrives an event using its ID from the URL
        public IActionResult OnGet(int id)
        {
            SelectedEvent = _eventRepo.GetEventById(id);

            //Return 404 if the event does not exsist
            if (SelectedEvent == null)
            {
                return NotFound();
            }

            //Retrive the authenticated user's ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //Check wheater the user is already registered
            if (int.TryParse(userId, out int currentUserId))
            {
                IsRegistered = _registrationRepo.IsRegistered(currentUserId, id);
            }
            return Page();
        }

        // Registers the current user for an event
        public IActionResult OnPostJoin(int id, string? view)
        {
            // Require the user to be authenticated
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            // Retrieve the authenticated user's ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int currentUserId))
            {
                return Forbid();
            }

            // Check whether the event exists
            if (_eventRepo.GetEventById(id) == null)
            {
                return NotFound();
            }

            // Prevent duplicate registrations
            if (_registrationRepo.IsRegistered(currentUserId, id))
            {
                return RedirectToPage(new { id, view });
            }

            // Create a new registration
            Registration registration = new Registration
            {
                UserId = currentUserId,
                EventId = id,
                RegisteredAt = DateTime.Now
            };

            // Save the registration
            _registrationRepo.AddRegistration(registration);

            return RedirectToPage(new { id, view });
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
