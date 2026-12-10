using System;
using ZealandZooLib.model;
using Microsoft.EntityFrameworkCore;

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

    public Event? DeleteEvent(int eventId)
    {
        var eventToDelete = GetEventById(eventId);
        if (eventToDelete != null)
        {
            _DBcontext.Events.Remove(eventToDelete);
            _DBcontext.SaveChanges();
        }
        return eventToDelete;
    }

    public Event UpdateEvent(Event updatedEvent)
    {
        _DBcontext.Events.Update(updatedEvent);
        _DBcontext.SaveChanges();
        return updatedEvent;
    }

    //public Event? GetEventById(int eventId)
    //{
    //    return _DBcontext.Events.Find(eventId);
    //}
    // Retrieves upcoming events from the database, including their categories.
    public List<Event> GetUpcomingEvents()
    {
        return _DBcontext.Events
            .Include(e => e.Category)
            .Where(e => e.StartTime >= DateTime.Now)
            .OrderBy(e => e.StartTime)
            .ToList();
    }

    public Event? GetEventById(int eventId)
    {
        //Retrive a single event and its category from the database
        return _DBcontext.Events
            .Include(e => e.Category)
            .FirstOrDefault(e => e.EventId == eventId);


    }
}
