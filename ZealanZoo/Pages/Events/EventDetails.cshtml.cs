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

        // Number of registered participants
        public int RegisteredCount { get; private set; }

        // Number of available spots, or null for unlimited capacity
        public int? AvailableSpots { get; private set; }

        // Indicates whether the event has reached its capacity
        public bool IsFull { get; private set; }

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

            // Retrieve the number of registered participants
            RegisteredCount = _registrationRepo.GetRegistrationCount(id);

            // Calculate available spots for events with a participant limit
            if (SelectedEvent.MaxParticipants.HasValue)
            {
                AvailableSpots = Math.Max(
                    0, SelectedEvent.MaxParticipants.Value - RegisteredCount);

                IsFull = AvailableSpots == 0;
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

        // Registers the current user while respecting the event capacity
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

            // Attempt to register the user
            RegistrationResult result =
                _registrationRepo.TryAddRegistration(currentUserId, id);

            // Handle the registration result
            switch (result)
            {
                case RegistrationResult.EventNotFound:
                    return NotFound();

                case RegistrationResult.EventFull:
                    TempData["RegistrationMessage"] = "This event is full.";
                    break;

                case RegistrationResult.AlreadyRegistered:
                    TempData["RegistrationMessage"] = "You are already registered.";
                    break;

                case RegistrationResult.Success:
                    TempData["RegistrationMessage"] = "Registration successful.";
                    break;
            }

            return RedirectToPage(new { id, view });
        }


        // Cancels the current user's registration
        public IActionResult OnPostCancelRegistration(int id, string? view)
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

            // Remove the current user's registration
            if (_registrationRepo.RemoveRegistration(currentUserId, id))
            {
                TempData["RegistrationMessage"] = "Registration cancelled.";
            }
            else
            {
                TempData["RegistrationMessage"] = "You are not registered.";
            }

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
