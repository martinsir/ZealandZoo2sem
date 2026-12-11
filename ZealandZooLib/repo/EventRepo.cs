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

    // Adds a new event to the database and saves changes.
    public Event AddEvent(Event newEvent)
    {
        _DBcontext.Events.Add(newEvent);
        _DBcontext.SaveChanges();
        return newEvent;
    }

    // Deletes an event from the database based on the provided event ID.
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

    // Updates an existing event in the database and saves changes.
    public Event UpdateEvent(Event updatedEvent)
    {
        _DBcontext.Events.Update(updatedEvent);
        _DBcontext.SaveChanges();
        return updatedEvent;
    }

    // Should be maybe be deleted. Should be Discussed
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

    // Retrieves the events that start in the period [from, to), including their categories.
    public List<Event> GetEventsBetween(DateTime from, DateTime to)
    {
        return _DBcontext.Events
            .Include(e => e.Category)
            .Where(e => e.StartTime >= from && e.StartTime < to)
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
