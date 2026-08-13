using Assignment1_EventSignup.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Assignment1_EventSignup.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var context =
                services.GetRequiredService<ApplicationDbContext>();

            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<IdentityUser>>();

            await context.Database.MigrateAsync();

            string[] roles = { "Organizer", "Attendee" };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole(roleName));

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create role {roleName}: " +
                            string.Join(
                                ", ",
                                roleResult.Errors.Select(
                                    error => error.Description)));
                    }
                }
            }

            const string organizerEmail =
                "organizer@eventmanager.com";

            const string organizerPassword =
                "Organizer123!";

            var organizer =
                await userManager.FindByEmailAsync(organizerEmail);

            if (organizer == null)
            {
                organizer = new IdentityUser
                {
                    UserName = organizerEmail,
                    Email = organizerEmail,
                    EmailConfirmed = true
                };

                var organizerResult =
                    await userManager.CreateAsync(
                        organizer,
                        organizerPassword);

                if (!organizerResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Organizer user: " +
                        string.Join(
                            ", ",
                            organizerResult.Errors.Select(
                                error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(
                    organizer,
                    "Organizer"))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(
                        organizer,
                        "Organizer");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not assign the Organizer role: " +
                        string.Join(
                            ", ",
                            roleResult.Errors.Select(
                                error => error.Description)));
                }
            }

            const string attendeeEmail =
                "attendee@eventmanager.com";

            const string attendeePassword =
                "Attendee123!";

            var attendee =
                await userManager.FindByEmailAsync(attendeeEmail);

            if (attendee == null)
            {
                attendee = new IdentityUser
                {
                    UserName = attendeeEmail,
                    Email = attendeeEmail,
                    EmailConfirmed = true
                };

                var attendeeResult =
                    await userManager.CreateAsync(
                        attendee,
                        attendeePassword);

                if (!attendeeResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create Attendee user: " +
                        string.Join(
                            ", ",
                            attendeeResult.Errors.Select(
                                error => error.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(
                    attendee,
                    "Attendee"))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(
                        attendee,
                        "Attendee");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not assign the Attendee role: " +
                        string.Join(
                            ", ",
                            roleResult.Errors.Select(
                                error => error.Description)));
                }
            }

            // Prevent duplicate sample events.
            if (await context.Events.AnyAsync())
            {
                return;
            }

            var event1 = new Event
            {
                Title = "Routing Workshop",
                Description =
                    "A practical workshop about ASP.NET Core routing.",
                Date = new DateTime(2026, 9, 10, 10, 0, 0),
                Location = "Algonquin College",
                BannerUrl = null,
                OrganizerUserId = organizer.Id
            };

            var event2 = new Event
            {
                Title = "Tech Conference 2026",
                Description =
                    "A conference about cloud, AI, and enterprise applications.",
                Date = new DateTime(2026, 9, 17, 9, 0, 0),
                Location = "Ottawa Convention Centre",
                BannerUrl = null,
                OrganizerUserId = organizer.Id
            };

            var event3 = new Event
            {
                Title = "EF Core Bootcamp",
                Description =
                    "A training session about Entity Framework Core and Azure SQL.",
                Date = new DateTime(2026, 9, 24, 13, 0, 0),
                Location = "Online",
                BannerUrl = null,
                OrganizerUserId = organizer.Id
            };

            event1.Attendees.AddRange(new[]
            {
                new Attendee
                {
                    Name = "Alice Smith",
                    Email = "alice@example.com",
                    UserId = attendee.Id
                },
                new Attendee
                {
                    Name = "Bob Jones",
                    Email = "bob@example.com"
                }
            });

            event2.Attendees.AddRange(new[]
            {
                new Attendee
                {
                    Name = "Carol White",
                    Email = "carol@example.com"
                },
                new Attendee
                {
                    Name = "David Brown",
                    Email = "david@example.com"
                }
            });

            event3.Attendees.AddRange(new[]
            {
                new Attendee
                {
                    Name = "Emma Wilson",
                    Email = "emma@example.com"
                },
                new Attendee
                {
                    Name = "Frank Green",
                    Email = "frank@example.com"
                }
            });

            context.Events.AddRange(event1, event2, event3);
            await context.SaveChangesAsync();
        }
    }
}
