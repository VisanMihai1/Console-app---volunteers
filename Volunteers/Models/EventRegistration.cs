using System;

namespace VolunteerManagement
{
    public class EventRegistration
    {
        public Guid RegistrationId { get; set; } = Guid.NewGuid();

        // Legăm voluntarul de eveniment folosind GUID-urile lor
        public Guid VolunteerId { get; set; }
        public Guid EventId { get; set; }

        // AICI punem codul tău ușor transmisibil (ex: ABC123456)
        public string EventBadgeId { get; set; }

        public EventRegistration(Guid volunteerId, Guid eventId)
        {
            VolunteerId = volunteerId;
            EventId = eventId;

            // Folosim clasa Utility creată de noi anterior pentru a genera codul pe loc
            EventBadgeId = Utility.GenerateBadgeId();
        }
    }
}

