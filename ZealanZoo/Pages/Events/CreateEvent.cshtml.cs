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
