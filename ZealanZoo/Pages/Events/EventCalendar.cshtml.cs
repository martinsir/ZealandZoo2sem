using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages.Events
{
    public class EventCalendarModel : PageModel
    {
        // Repository used to retrieve events from the database
        private readonly EventRepo _eventRepo;

        // The events that start in the month being shown
        private List<Event> _events = new();

        public EventCalendarModel(EventRepo eventRepo)
        {
            _eventRepo = eventRepo;
        }

        // The month to show, e.g. /Events/EventCalendar?year=2026&month=12
        [BindProperty(SupportsGet = true)]
        public int? Year { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? Month { get; set; }

        // The first day of the month being shown
        public DateTime FirstDay { get; private set; }

        public int DaysInMonth { get; private set; }

        // Empty cells before the 1st (Monday is the first column)
        public int EmptyCells { get; private set; }

        public DateTime PreviousMonth { get; private set; }

        public DateTime NextMonth { get; private set; }

        public void OnGet()
        {
            var today = DateTime.Today;

            // Fall back to the current month if the query string is missing or invalid
            if (Year is >= 2000 and <= 2100 && Month is >= 1 and <= 12)
            {
                FirstDay = new DateTime(Year.Value, Month.Value, 1);
            }
            else
            {
                FirstDay = new DateTime(today.Year, today.Month, 1);
            }

            DaysInMonth = DateTime.DaysInMonth(FirstDay.Year, FirstDay.Month);
            EmptyCells = ((int)FirstDay.DayOfWeek + 6) % 7;
            PreviousMonth = FirstDay.AddMonths(-1);
            NextMonth = FirstDay.AddMonths(1);

            _events = _eventRepo.GetEventsBetween(FirstDay, NextMonth);
        }

        // The events that start on the given day of the month
        public List<Event> EventsOn(int day)
        {
            var date = FirstDay.AddDays(day - 1);
            return _events.Where(e => e.StartTime.Date == date).ToList();
        }

        // The category colour, or grey if the event has none (or an invalid one)
        public string ColorFor(Event zooEvent)
        {
            var color = zooEvent.Category?.Color;

            if (color != null && Regex.IsMatch(color, "^#[0-9A-Fa-f]{6}$"))
            {
                return color;
            }

            return "#6c757d";
        }
    }
}
