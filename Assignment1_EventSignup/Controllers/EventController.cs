using System.Linq;
using Assignment1_EventSignup.Models;
using Microsoft.AspNetCore.Mvc;


namespace Assignment1_EventSignup.Controllers
{
    public class EventController : Controller
    {
        private static List<Event> events = new List<Event>()
        {
            new Event
            {
                Id = 1,
                Title = "Career Fair",
                Date = new DateTime(2026, 8, 1),
                Location = "Gym"
            },

            new Event
            {
                Id = 2,
                Title = "Tech Talk",
                Date = new DateTime(2026, 8, 8),
                Location = "Auditorium"
            },

            new Event
            {
                Id = 3,
                Title = "Hack Night",
                Date = new DateTime(2026, 8, 15),
                Location = "Library"
            }
        };

        public IActionResult Index()
        {
            ViewData["Title"] = "Event Manager";

            return View(events);
        }
        public IActionResult ManageAttendees(int id)
        {
            var selectedEvent = events.FirstOrDefault(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }
        [HttpPost]
        public IActionResult SignUp(int eventId, string name, string email)
        {
            var selectedEvent = events.FirstOrDefault(e => e.Id == eventId);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            selectedEvent.Attendees.Add(new Attendee
            {
                Name = name,
                Email = email
            });

            ViewData["Message"] = "Attendee registered!";

            return View("ManageAttendees", selectedEvent);
        }
    }
}