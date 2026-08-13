using Assignment1_EventSignup.Data;
using Assignment1_EventSignup.Hubs;
using Assignment1_EventSignup.Models;
using Assignment1_EventSignup.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment1_EventSignup.Controllers
{
    [Authorize]
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobStorageService _blobStorageService;
        private readonly IHubContext<EventHub> _hubContext;

        public EventController(
            ApplicationDbContext context,
            BlobStorageService blobStorageService,
            IHubContext<EventHub> hubContext)
        {
            _context = context;
            _blobStorageService = blobStorageService;
            _hubContext = hubContext;
        }

        // Anyone can view the event listing.
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .OrderBy(e => e.Date)
                .ToListAsync();

            return View(events);
        }

        // Anyone can view event details.
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            var currentUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewData["CurrentUserAttendeeId"] =
                string.IsNullOrWhiteSpace(currentUserId)
                    ? null
                    : selectedEvent.Attendees
                        .FirstOrDefault(a => a.UserId == currentUserId)
                        ?.Id;

            return View(selectedEvent);
        }

        // Only Organizers can display the Create form.
        [Authorize(Roles = "Organizer")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Only Organizers can create events.
        [Authorize(Roles = "Organizer")]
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

            newEvent.OrganizerUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Only Organizers can display the Edit form.
        [Authorize(Roles = "Organizer")]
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

        // Only Organizers can edit events.
        [Authorize(Roles = "Organizer")]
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
            existingEvent.Description =
                updatedEvent.Description.Trim();
            existingEvent.Date = updatedEvent.Date;
            existingEvent.Location = updatedEvent.Location.Trim();

            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Details),
                new { id = existingEvent.Id });
        }

        // Only Organizers can display the Delete confirmation.
        [Authorize(Roles = "Organizer")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var selectedEvent = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            return View(selectedEvent);
        }

        // Only Organizers can delete events.
        [Authorize(Roles = "Organizer")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            _context.Events.Remove(selectedEvent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Only Organizers can open the attendee management page.
        [Authorize(Roles = "Organizer")]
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

        // Only Organizers can add attendees.
        [Authorize(Roles = "Organizer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(
            int eventId,
            string name,
            string email)
        {
            var selectedEvent =
                await _context.Events.FindAsync(eventId);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            name = name.Trim();
            email = email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email))
            {
                TempData["Message"] =
                    "The attendee name and email are required.";

                return RedirectToAction(
                    nameof(ManageAttendees),
                    new { id = eventId });
            }

            bool duplicateEmail = await _context.Attendees
                .AnyAsync(a =>
                    a.EventId == eventId &&
                    a.Email.ToLower() == email);

            if (duplicateEmail)
            {
                TempData["Message"] =
                    "This email is already registered for this event.";

                return RedirectToAction(
                    nameof(ManageAttendees),
                    new { id = eventId });
            }

            var attendee = new Attendee
            {
                Name = name,
                Email = email,
                EventId = eventId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            TempData["Message"] =
                "Attendee added successfully.";

            return RedirectToAction(
                nameof(ManageAttendees),
                new { id = eventId });
        }

        // Only Organizers can display the Edit Attendee form.
        [Authorize(Roles = "Organizer")]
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

        // Only Organizers can save attendee changes.
        [Authorize(Roles = "Organizer")]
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

        // Only Organizers can display attendee deletion confirmation.
        [Authorize(Roles = "Organizer")]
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

        // Only Organizers can permanently delete an attendee.
        [Authorize(Roles = "Organizer")]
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

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("events/{eventId:int}/register")]
        public async Task<IActionResult> Register(int eventId)
        {
            var selectedEvent = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (selectedEvent == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool alreadyRegistered = selectedEvent.Attendees
                .Any(a => a.UserId == userId);

            if (alreadyRegistered)
            {
                TempData["Message"] =
                    "You are already registered for this event.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = eventId });
            }

            var email =
                User.FindFirstValue(ClaimTypes.Email) ??
                User.Identity?.Name ??
                "attendee@example.com";

            var attendee = new Attendee
            {
                Name = email,
                Email = email.Trim().ToLowerInvariant(),
                UserId = userId,
                EventId = eventId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            await SendAttendeeUpdateAsync(eventId, attendee.Name);

            if (!string.IsNullOrWhiteSpace(selectedEvent.OrganizerUserId))
            {
                await _hubContext.Clients
                    .User(selectedEvent.OrganizerUserId)
                    .SendAsync(
                        "ReceiveOrganizerNotification",
                        $"{attendee.Email} just registered for your {selectedEvent.Title}.");
            }

            TempData["Message"] =
                "You are registered for this event.";

            return RedirectToAction(
                nameof(Details),
                new { id = eventId });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("events/{eventId:int}/unregister")]
        public async Task<IActionResult> Unregister(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a =>
                    a.EventId == eventId &&
                    a.UserId == userId);

            if (attendee == null)
            {
                TempData["Message"] =
                    "You are not registered for this event.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = eventId });
            }

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            await SendAttendeeUpdateAsync(eventId, attendee.Name);

            TempData["Message"] =
                "You have unregistered from this event.";

            return RedirectToAction(
                nameof(Details),
                new { id = eventId });
        }

        private async Task SendAttendeeUpdateAsync(
            int eventId,
            string attendeeName)
        {
            var attendees = await _context.Attendees
                .Where(a => a.EventId == eventId)
                .OrderBy(a => a.Name)
                .Select(a => new
                {
                    a.Name,
                    a.Email
                })
                .ToListAsync();

            await _hubContext.Clients
                .Group($"event-{eventId}")
                .SendAsync(
                    "ReceiveAttendeeUpdate",
                    new
                    {
                        AttendeeCount = attendees.Count,
                        AttendeeName = attendeeName,
                        Attendees = attendees
                    });
        }
    }
}
