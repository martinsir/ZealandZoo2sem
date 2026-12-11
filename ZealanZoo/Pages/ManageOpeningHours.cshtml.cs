using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZealandZooLib.model;
using ZealandZooLib.repo;

namespace ZealanZoo.Pages
{
    // Kun medarbejdere (Staff) må rette åbningstiderne
    [Authorize(Roles = "Staff")]
    public class ManageOpeningHoursModel : PageModel
    {
        private readonly OpeningHourRepo _repo;

        // Ugedagene i den rækkefølge, de vises (mandag først). Weekday i databasen følger DayOfWeek: 0 = søndag.
        private static readonly DayOfWeek[] WeekOrder =
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        private static readonly CultureInfo Danish = CultureInfo.GetCultureInfo("da-DK");

        public ManageOpeningHoursModel(OpeningHourRepo repo)
        {
            _repo = repo;
        }

        // Formularens felt for én ugedag. Tiderne er tekst ("HH:mm") fra <input type="time">.
        public class DayInput
        {
            public byte Weekday { get; set; }
            public bool IsClosed { get; set; }
            public string? Opens { get; set; }
            public string? Closes { get; set; }
        }

        // Formularens felter for en særlig dag
        public class SpecialInput
        {
            public DateOnly? Date { get; set; }
            public bool IsClosed { get; set; }
            public string? Opens { get; set; }
            public string? Closes { get; set; }
            public string? Note { get; set; }
        }

        public List<DayInput> Days { get; private set; } = new();
        public List<SpecialOpeningHour> SpecialDays { get; private set; } = new();

        // Bruges til at beholde det, brugeren skrev, hvis formularen har en fejl
        public SpecialInput NewSpecial { get; private set; } = new();

        [TempData]
        public string? Message { get; set; }

        public string? Error { get; private set; }

        public void OnGet()
        {
            Days = LoadDays();
            SpecialDays = LoadSpecialDays();
        }

        // Gemmer de faste tider for hele ugen
        public IActionResult OnPostSaveWeek(List<DayInput> days)
        {
            // Der skal være præcis én række pr. ugedag
            if (days.Any(d => d.Weekday > 6) || days.Select(d => d.Weekday).Distinct().Count() != days.Count)
            {
                return BadRequest();
            }

            var toSave = new List<(byte Weekday, TimeOnly? Opens, TimeOnly? Closes)>();

            foreach (var day in days)
            {
                var problem = ReadTimes(day.IsClosed, day.Opens, day.Closes, out var opens, out var closes);

                if (problem != null)
                {
                    // Vis formularen igen med det, brugeren skrev
                    Error = $"{Danish.DateTimeFormat.GetDayName((DayOfWeek)day.Weekday)}: {problem}";
                    Days = days;
                    SpecialDays = LoadSpecialDays();
                    return Page();
                }

                toSave.Add((day.Weekday, opens, closes));
            }

            _repo.SaveWeek(toSave);
            Message = "De faste åbningstider er gemt.";
            return RedirectToPage();
        }

        // Opretter en særlig dag, eller retter den, hvis datoen allerede findes
        public IActionResult OnPostAddSpecial(SpecialInput input)
        {
            string? problem = null;
            TimeOnly? opens = null;
            TimeOnly? closes = null;

            if (input.Date == null)
            {
                problem = "Vælg en dato.";
            }
            else if (input.Note != null && input.Note.Length > 200)
            {
                problem = "Noten må højst være 200 tegn.";
            }
            else
            {
                problem = ReadTimes(input.IsClosed, input.Opens, input.Closes, out opens, out closes);
            }

            if (problem != null)
            {
                Error = problem;
                NewSpecial = input;
                Days = LoadDays();
                SpecialDays = LoadSpecialDays();
                return Page();
            }

            _repo.SaveSpecial(new SpecialOpeningHour
            {
                Date = input.Date!.Value,
                IsClosed = input.IsClosed,
                Opens = opens,
                Closes = closes,
                Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim()
            });

            Message = "Den særlige dag er gemt.";
            return RedirectToPage();
        }

        // Sletter en særlig dag
        public IActionResult OnPostDeleteSpecial(int id)
        {
            _repo.DeleteSpecial(id);
            Message = "Den særlige dag er slettet.";
            return RedirectToPage();
        }

        // Teksten til en særlig dag i listen
        public string TimeText(SpecialOpeningHour special)
        {
            return special.IsClosed ? "Lukket" : $"{special.Opens:HH\\:mm}–{special.Closes:HH\\:mm}";
        }

        // Fylder formularen med de tider, der ligger i databasen
        private List<DayInput> LoadDays()
        {
            var week = _repo.GetWeek();

            return WeekOrder.Select(day =>
            {
                var row = week.FirstOrDefault(o => o.Weekday == (byte)day);

                return new DayInput
                {
                    Weekday = (byte)day,
                    IsClosed = row == null,
                    Opens = row?.Opens.ToString("HH:mm", CultureInfo.InvariantCulture),
                    Closes = row?.Closes.ToString("HH:mm", CultureInfo.InvariantCulture)
                };
            }).ToList();
        }

        private List<SpecialOpeningHour> LoadSpecialDays()
        {
            return _repo.GetSpecialFrom(DateOnly.FromDateTime(DateTime.Today));
        }

        // Tolker tiderne fra formularen. Giver en fejltekst, hvis noget er galt, ellers null.
        private static string? ReadTimes(bool isClosed, string? opensText, string? closesText,
                                         out TimeOnly? opens, out TimeOnly? closes)
        {
            opens = null;
            closes = null;

            // Lukket: tiderne ignoreres
            if (isClosed)
            {
                return null;
            }

            if (!TryParseTime(opensText, out opens) || !TryParseTime(closesText, out closes))
            {
                return "Ugyldigt klokkeslæt.";
            }

            if (opens == null || closes == null)
            {
                return "Angiv både åbnings- og lukketid, eller sæt hak ved Lukket.";
            }

            if (closes <= opens)
            {
                return "Lukketid skal være efter åbningstid.";
            }

            return null;
        }

        // "14:00" bliver til et klokkeslæt. Tom tekst giver null. Ugyldig tekst giver false.
        private static bool TryParseTime(string? text, out TimeOnly? time)
        {
            time = null;

            if (string.IsNullOrWhiteSpace(text))
            {
                return true;
            }

            if (TimeOnly.TryParseExact(text, new[] { "HH:mm", "HH:mm:ss" },
                                       CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                time = parsed;
                return true;
            }

            return false;
        }
    }
}
