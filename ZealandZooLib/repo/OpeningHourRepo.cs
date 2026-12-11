using ZealandZooLib.model;

namespace ZealandZooLib.repo;

public class OpeningHourRepo
{
    private readonly ZealandProjectsContext _DBcontext;

    public OpeningHourRepo(ZealandProjectsContext DBcontext)
    {
        _DBcontext = DBcontext;
    }

    // De faste åbningstider. En ugedag uden række betyder lukket.
    public List<OpeningHour> GetWeek()
    {
        return _DBcontext.OpeningHours.ToList();
    }

    // Særlige dage (lukket eller ændrede tider) i en periode
    public List<SpecialOpeningHour> GetSpecial(DateOnly from, DateOnly to)
    {
        return _DBcontext.SpecialOpeningHours
            .Where(s => s.Date >= from && s.Date <= to)
            .OrderBy(s => s.Date)
            .ToList();
    }

    // Alle særlige dage fra en bestemt dato og frem
    public List<SpecialOpeningHour> GetSpecialFrom(DateOnly from)
    {
        return _DBcontext.SpecialOpeningHours
            .Where(s => s.Date >= from)
            .OrderBy(s => s.Date)
            .ToList();
    }

    // Gemmer de faste tider for hele ugen i ét hug.
    // Opens/Closes = null betyder lukket, og så findes der ingen række for ugedagen.
    public void SaveWeek(IEnumerable<(byte Weekday, TimeOnly? Opens, TimeOnly? Closes)> days)
    {
        var existingRows = _DBcontext.OpeningHours.ToList();

        foreach (var day in days)
        {
            var existing = existingRows.FirstOrDefault(o => o.Weekday == day.Weekday);

            if (day.Opens == null || day.Closes == null)
            {
                // Lukket: fjern rækken, hvis den findes
                if (existing != null)
                {
                    _DBcontext.OpeningHours.Remove(existing);
                }
            }
            else if (existing == null)
            {
                _DBcontext.OpeningHours.Add(new OpeningHour
                {
                    Weekday = day.Weekday,
                    Opens = day.Opens.Value,
                    Closes = day.Closes.Value
                });
            }
            else
            {
                existing.Opens = day.Opens.Value;
                existing.Closes = day.Closes.Value;
            }
        }

        // Ét SaveChanges, så enten bliver hele ugen gemt eller ingenting
        _DBcontext.SaveChanges();
    }

    // Opretter en særlig dag, eller retter den, hvis datoen allerede findes
    public void SaveSpecial(SpecialOpeningHour special)
    {
        var existing = _DBcontext.SpecialOpeningHours.FirstOrDefault(s => s.Date == special.Date);

        if (existing == null)
        {
            _DBcontext.SpecialOpeningHours.Add(special);
        }
        else
        {
            existing.IsClosed = special.IsClosed;
            existing.Opens = special.Opens;
            existing.Closes = special.Closes;
            existing.Note = special.Note;
        }

        _DBcontext.SaveChanges();
    }

    // Sletter en særlig dag, så den faste tid gælder igen
    public void DeleteSpecial(int specialId)
    {
        var existing = _DBcontext.SpecialOpeningHours.FirstOrDefault(s => s.SpecialId == specialId);

        if (existing != null)
        {
            _DBcontext.SpecialOpeningHours.Remove(existing);
            _DBcontext.SaveChanges();
        }
    }
}
