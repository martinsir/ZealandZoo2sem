using System;
using ZealandZooLib.model;

namespace ZealandZooLib.repo;

public class EventRepo
{

    private readonly ZealandProjectsContext _DBcontext;

    public EventRepo(ZealandProjectsContext DBcontext)
    {
        _DBcontext = DBcontext;
    }

    public Event AddEvent(Event newEvent)
    {
        _DBcontext.Events.Add(newEvent);
        _DBcontext.SaveChanges();
        return newEvent;
    }
}
