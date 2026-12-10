using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages
{
    public class OpeningHoursModel : PageModel
    {
        private readonly OpeningHourRepo _repo;
        private List<OpeningHour> _week = new();
        private List<SpecialOpeningHour> _special = new();

        public OpeningHoursModel(OpeningHourRepo repo)
        {
            _repo = repo;
        }

        public DateOnly Month { get; private set; }
        public int DaysInMonth { get; private set; }

        // Tomme felter før den 1. (mandag er første kolonne)
        public int EmptyCells { get; private set; }

        public void OnGet()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            Month = new DateOnly(today.Year, today.Month, 1);
            DaysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            EmptyCells = ((int)Month.DayOfWeek + 6) % 7;

            _week = _repo.GetWeek();
            _special = _repo.GetSpecial(Month, Month.AddMonths(1).AddDays(-1));
        }

        // Den faste tid for en ugedag
        public string WeekdayText(DayOfWeek day)
        {
            var hour = _week.FirstOrDefault(o => o.Weekday == (byte)day);
            return hour == null ? "Lukket" : $"{hour.Opens:HH\\:mm}–{hour.Closes:HH\\:mm}";
        }

        // Tiden for en bestemt dato. Særlige dage går forud for de faste tider.
        public string DateText(DateOnly date)
        {
            var special = _special.FirstOrDefault(s => s.Date == date);
            if (special == null) return WeekdayText(date.DayOfWeek);

            return special.IsClosed ? "Lukket" : $"{special.Opens:HH\\:mm}–{special.Closes:HH\\:mm}";
        }

        public string? Note(DateOnly date) => _special.FirstOrDefault(s => s.Date == date)?.Note;
    }
}
