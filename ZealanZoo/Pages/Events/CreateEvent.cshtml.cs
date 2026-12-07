using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo
{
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

            NewEvent.CreatedAt = DateTime.Now;
            NewEvent.CreatedByUserId = 1;

            _eventRepo.AddEvent(NewEvent);
            return RedirectToPage("/Index");
        }

        private void LoadCategories()
        {
            Categories = new SelectList(_context.EventCategories.ToList(), "CategoryId", "Name");
        }
    }
}
