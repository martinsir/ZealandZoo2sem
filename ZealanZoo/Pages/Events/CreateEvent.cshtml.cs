using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo
{
    [Authorize(Roles = "Staff")]
    public class CreateEventModel : PageModel
    {
        private readonly EventRepo _eventRepo;
        private readonly ZealandProjectsContext _context;

        public CreateEventModel(EventRepo eventRepo, ZealandProjectsContext context)
        {
            _eventRepo = eventRepo;
            _context = context;
        }

        [BindProperty]
        public Event NewEvent { get; set; } = new();

        public SelectList Categories { get; set; }

        public void OnGet()
        {
            NewEvent.StartTime = DateTime.Now;
            NewEvent.EndTime = DateTime.Now.AddDays(1);
            LoadCategories();
        }

        public IActionResult OnPost()
        {
            // Navigation properties aren't posted by the form, so drop their validation
            ModelState.Remove("NewEvent.Category");
            ModelState.Remove("NewEvent.CreatedByUser");

            //validate the event title
            if (string.IsNullOrWhiteSpace(NewEvent.Title))
            {
                ModelState.AddModelError("NewEvent.Title", "Title is required.");
            }
            else if (NewEvent.Title.Length > 100)
            {
                ModelState.AddModelError("NewEvent.Title", "Title cannot exceed 100 characters.");
            }

            //Validate the event description
            if (string.IsNullOrWhiteSpace(NewEvent.Description))
            {
                ModelState.AddModelError("NewEvent.Description", "Description is required.");
            }

            //Validate the selected category
            if (!_context.EventCategories.Any(c => c.CategoryId == NewEvent.CategoryId))
            {
                ModelState.AddModelError("NewEvent.CategoryId", "Please select a valid category");
            }

            //Validate participant limit
            if (NewEvent.MaxParticipants.HasValue && NewEvent.MaxParticipants.Value <= 0)
            {
                ModelState.AddModelError("NewEvent.MaxParticipants", "Maximum participants must be greater than zero.");
            }


            if (NewEvent.EndTime <= NewEvent.StartTime)
                ModelState.AddModelError("NewEvent.EndTime", "End time must be after start time.");

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return Page();
            }

            // Retrieve the authenticated user's ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Validate the user ID
            if (!int.TryParse(userId, out int createdByUserId))
            {
                return Forbid();
            }

            // Assign the event creator
            NewEvent.CreatedAt = DateTime.Now;
            NewEvent.CreatedByUserId = createdByUserId;

            _eventRepo.AddEvent(NewEvent);
            return RedirectToPage("/Index");
        }

        private void LoadCategories()
        {
            Categories = new SelectList(_context.EventCategories.ToList(), "CategoryId", "Name");
        }
    }
}
