using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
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

            if (EventToEdit.EndTime <= EventToEdit.StartTime)
                ModelState.AddModelError("EventToEdit.EndTime", "End time must be after start time.");

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return Page();
            }

            var existing = _eventRepo.GetEventById(id);
            if (existing == null)
            {
                return NotFound();
            }

            // Copy only the fields the form edits, so CreatedAt and CreatedByUserId can't be overwritten by the form
            existing.Title = EventToEdit.Title;
            existing.Description = EventToEdit.Description;
            existing.StartTime = EventToEdit.StartTime;
            existing.EndTime = EventToEdit.EndTime;
            existing.MaxParticipants = EventToEdit.MaxParticipants;
            existing.CategoryId = EventToEdit.CategoryId;

            _eventRepo.UpdateEvent(existing);
            return RedirectToPage("/Events/EventDetails", new { id, view });
        }

        private void LoadCategories()
        {
            Categories = new SelectList(_context.EventCategories.ToList(), "CategoryId", "Name");
        }
    }
}
