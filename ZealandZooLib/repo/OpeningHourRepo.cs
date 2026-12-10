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
}
