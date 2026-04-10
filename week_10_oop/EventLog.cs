using System.Collections;

namespace week_10_oop;

public class EventLog : IEnumerable<Event>
{
    private List<Event> _events = new List<Event>();
    public void Add(Event e)
    {
        _events.Add(e); 
    }

    public IEnumerator<Event> GetEnumerator()
    {
        foreach (var e in _events)
        {
            yield return e;
        }
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerable<Event> GetEventsByType(Event.EventType type)
    {
        foreach (var e in _events)
        {
            if (e.Type == type)
            {
                yield return e;
            }
        }
    }
}