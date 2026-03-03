using System;

namespace VolunteerManagement
{
    public class Event
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public int RequiredVolunteers { get; set; }
        // Aici am putea adăuga data de început, data de sfârșit, locația, etc.

        public Event(string name, int requiredVolunteers)
        {
            Name = name;
            RequiredVolunteers = requiredVolunteers;
        }
    }
}

