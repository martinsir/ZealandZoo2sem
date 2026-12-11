using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages.Events
{
    [Authorize(Roles = "Staff")]
    public class EditEventModel : PageModel
    {
        private readonly EventRepo _eventRepo;
        private readonly ZealandProjectsContext _context;

        public EditEventModel(EventRepo eventRepo, ZealandProjectsContext context)
        {
            _eventRepo = eventRepo;
            _context = context;
        }

        [BindProperty]
        public Event EventToEdit { get; set; } = new();

        public SelectList Categories { get; set; }

        // Loads the selected event so the form opens with its current values
        public IActionResult OnGet(int id)
        {
            var existing = _eventRepo.GetEventById(id);
            if (existing == null)
            {
                return NotFound();
            }

            EventToEdit = existing;
            LoadCategories();
            return Page();
        }

        public IActionResult OnPost(int id, string? view)
        {
            // Navigation properties aren't posted by the form, so drop their validation
            ModelState.Remove("EventToEdit.Category");
            ModelState.Remove("EventToEdit.CreatedByUser");

            // Validate the event title
            if (string.IsNullOrWhiteSpace(EventToEdit.Title))
            {
                ModelState.AddModelError("EventToEdit.Title", "Title is required.");
            }
            else if (EventToEdit.Title.Length > 100)
            {
                ModelState.AddModelError("EventToEdit.Title", "Title cannot exceed 100 characters.");
            }

            // Validate the event description
            if (string.IsNullOrWhiteSpace(EventToEdit.Description))
            {
                ModelState.AddModelError("EventToEdit.Description", "Description is required.");
            }

            // Validate the selected category
            if (!_context.EventCategories.Any(c => c.CategoryId == EventToEdit.CategoryId))
            {
                ModelState.AddModelError("EventToEdit.CategoryId", "Please select a valid category.");
            }

            // Validate the participant limit
            if (EventToEdit.MaxParticipants.HasValue && EventToEdit.MaxParticipants.Value <= 0)
            {
                ModelState.AddModelError("EventToEdit.MaxParticipants", "Maximum participants must be greater than zero.");
            }

            if (EventToEdit.EndTime <= EventToEdit.StartTime)
                ModelState.AddModelError("EventToEdit.EndTime", "End time must be after start time.");

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return Page();
            }

            // Begin a transaction to prevent concurrent capacity changes
            using var transaction = _context.Database.BeginTransaction();

            // Lock the event during editing
            var existing = _context.Events
                .FromSqlInterpolated(
                    $"SELECT * FROM dbo.[Event] WITH (UPDLOCK, HOLDLOCK) WHERE EventId = {id}")
                .SingleOrDefault();

            if (existing == null)
            {
                return NotFound();
            }

            // Count existing registrations
            int registeredCount = _context.Registrations.Count(r =>
                r.EventId == id);

            // Prevent reducing capacity below the registration count
            if (EventToEdit.MaxParticipants.HasValue &&
                EventToEdit.MaxParticipants.Value < registeredCount)
            {
                ModelState.AddModelError(
                    "EventToEdit.MaxParticipants",
                    $"Maximum participants cannot be lower than the current number of registrations ({registeredCount}).");

                LoadCategories();
                return Page();
            }

            // Copy only the fields the form edits, so CreatedAt and CreatedByUserId can't be overwritten by the form
            existing.Title = EventToEdit.Title;
            existing.Description = EventToEdit.Description;
            existing.StartTime = EventToEdit.StartTime;
            existing.EndTime = EventToEdit.EndTime;
            existing.MaxParticipants = EventToEdit.MaxParticipants;
            existing.CategoryId = EventToEdit.CategoryId;

            _eventRepo.UpdateEvent(existing);

            // Complete the transaction
            transaction.Commit();

            return RedirectToPage("/Events/EventDetails", new { id, view });
        }

        private void LoadCategories()
        {
            Categories = new SelectList(_context.EventCategories.ToList(), "CategoryId", "Name");
        }
    }
}
