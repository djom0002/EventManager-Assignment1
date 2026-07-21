using Assignment1_EventSignup.Data;
using Assignment1_EventSignup.Models;
using Assignment1_EventSignup.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1_EventSignup.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobStorageService _blobStorageService;

        public EventController(
            ApplicationDbContext context,
            BlobStorageService blobStorageService)
        {
            _context = context;
            _blobStorageService = blobStorageService;
        }

        // READ: Display all events
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .OrderBy(e => e.Date)
                .ToListAsync();

            return View(events);
        }

        // READ: Display one event and its attendees
        public async Task<IActionResult> Details(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }

        // CREATE: Display the Create Event form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Save a new event and upload its banner image
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Description,Date,Location")] Event newEvent,
            IFormFile? bannerImage)
        {
            if (!ModelState.IsValid)
            {
                return View(newEvent);
            }

            if (bannerImage != null && bannerImage.Length > 0)
            {
                string[] allowedExtensions =
                {
                    ".jpg",
                    ".jpeg",
                    ".png",
                    ".webp"
                };

                string extension = Path
                    .GetExtension(bannerImage.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "bannerImage",
                        "Only JPG, JPEG, PNG, and WEBP images are allowed.");

                    return View(newEvent);
                }

                const long maximumFileSize = 5 * 1024 * 1024;

                if (bannerImage.Length > maximumFileSize)
                {
                    ModelState.AddModelError(
                        "bannerImage",
                        "The image must be 5 MB or smaller.");

                    return View(newEvent);
                }

                newEvent.BannerUrl =
                    await _blobStorageService.UploadAsync(bannerImage);
            }

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Display the Edit Event form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var selectedEvent = await _context.Events.FindAsync(id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }

        // UPDATE: Save changes to an event and optionally replace its banner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Title,Description,Date,Location")] Event updatedEvent,
            IFormFile? bannerImage)
        {
            if (id != updatedEvent.Id)
            {
                return NotFound();
            }

            var existingEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == id);

            if (existingEvent == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                updatedEvent.BannerUrl = existingEvent.BannerUrl;
                return View(updatedEvent);
            }

            if (bannerImage != null && bannerImage.Length > 0)
            {
                string[] allowedExtensions =
                {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

                string extension = Path
                    .GetExtension(bannerImage.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "bannerImage",
                        "Only JPG, JPEG, PNG, and WEBP images are allowed.");

                    updatedEvent.BannerUrl = existingEvent.BannerUrl;
                    return View(updatedEvent);
                }

                const long maximumFileSize = 5 * 1024 * 1024;

                if (bannerImage.Length > maximumFileSize)
                {
                    ModelState.AddModelError(
                        "bannerImage",
                        "The image must be 5 MB or smaller.");

                    updatedEvent.BannerUrl = existingEvent.BannerUrl;
                    return View(updatedEvent);
                }

                existingEvent.BannerUrl =
                    await _blobStorageService.UploadAsync(bannerImage);
            }

            existingEvent.Title = updatedEvent.Title.Trim();
            existingEvent.Description = updatedEvent.Description.Trim();
            existingEvent.Date = updatedEvent.Date;
            existingEvent.Location = updatedEvent.Location.Trim();

            await _context.SaveChangesAsync();

            return RedirectToAction(
    nameof(Details),
    new { id = existingEvent.Id });
        }

        // Display attendees for one event
        [HttpGet]
        public async Task<IActionResult> ManageAttendees(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            ViewData["Message"] = TempData["Message"];

            return View(selectedEvent);
        }

        // ATTENDEE UPDATE: Display the Edit Attendee form
        [HttpGet]
        [Route("events/{eventId:int}/attendees/{attendeeId}/edit")]
        public async Task<IActionResult> EditAttendee(
            int eventId,
            string attendeeId)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a =>
                    a.Id == attendeeId &&
                    a.EventId == eventId);

            if (attendee == null)
            {
                return NotFound();
            }

            return View(attendee);
        }

        // ATTENDEE UPDATE: Save attendee changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("events/{eventId:int}/attendees/{attendeeId}/edit")]
        public async Task<IActionResult> EditAttendee(
            int eventId,
            string attendeeId,
            [Bind("Id,Name,Email,EventId")]
            Attendee updatedAttendee)
        {
            if (attendeeId != updatedAttendee.Id ||
                eventId != updatedAttendee.EventId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(updatedAttendee);
            }

            string cleanedEmail = updatedAttendee.Email
                .Trim()
                .ToLowerInvariant();

            bool duplicateEmail = await _context.Attendees
                .AnyAsync(a =>
                    a.EventId == eventId &&
                    a.Email.ToLower() == cleanedEmail &&
                    a.Id != attendeeId);

            if (duplicateEmail)
            {
                ModelState.AddModelError(
                    nameof(updatedAttendee.Email),
                    "This email is already registered for this event.");

                return View(updatedAttendee);
            }

            var existingAttendee = await _context.Attendees
                .FirstOrDefaultAsync(a =>
                    a.Id == attendeeId &&
                    a.EventId == eventId);

            if (existingAttendee == null)
            {
                return NotFound();
            }

            existingAttendee.Name = updatedAttendee.Name.Trim();
            existingAttendee.Email = cleanedEmail;

            await _context.SaveChangesAsync();

            TempData["Message"] =
                "Attendee updated successfully.";

            return RedirectToAction(
                nameof(ManageAttendees),
                new { id = eventId });
        }

        // ATTENDEE DELETE: Display confirmation page
        [HttpGet]
        [Route("events/{eventId:int}/attendees/{attendeeId}/delete")]
        public async Task<IActionResult> DeleteAttendee(
            int eventId,
            string attendeeId)
        {
            var attendee = await _context.Attendees
                .Include(a => a.Event)
                .FirstOrDefaultAsync(a =>
                    a.Id == attendeeId &&
                    a.EventId == eventId);

            if (attendee == null)
            {
                return NotFound();
            }

            return View(attendee);
        }

        // ATTENDEE DELETE: Permanently delete attendee
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route(
            "events/{eventId:int}/attendees/{attendeeId}/delete-confirmed")]
        public async Task<IActionResult> DeleteAttendeeConfirmed(
            int eventId,
            string attendeeId)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a =>
                    a.Id == attendeeId &&
                    a.EventId == eventId);

            if (attendee == null)
            {
                return NotFound();
            }

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            TempData["Message"] =
                "Attendee deleted successfully.";

            return RedirectToAction(
                nameof(ManageAttendees),
                new { id = eventId });
        }
    }
}