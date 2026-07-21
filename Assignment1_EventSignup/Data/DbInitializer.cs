using Assignment1_EventSignup.Models;

namespace Assignment1_EventSignup.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Events.Any())
            {
                return;
            }

            var event1 = new Event
            {
                Title = "Routing Workshop",
                Description = "A practical workshop about ASP.NET Core routing.",
                Date = new DateTime(2026, 9, 10, 10, 0, 0),
                Location = "Algonquin College",
                BannerUrl = null
            };

            var event2 = new Event
            {
                Title = "Tech Conference 2026",
                Description = "A conference about cloud, AI, and enterprise applications.",
                Date = new DateTime(2026, 9, 17, 9, 0, 0),
                Location = "Ottawa Convention Centre",
                BannerUrl = null
            };

            var event3 = new Event
            {
                Title = "EF Core Bootcamp",
                Description = "A training session about Entity Framework Core and Azure SQL.",
                Date = new DateTime(2026, 9, 24, 13, 0, 0),
                Location = "Online",
                BannerUrl = null
            };

            event1.Attendees.AddRange(new[]
            {
                new Attendee
                {
                    Name = "Alice Smith",
                    Email = "alice@example.com"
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
            context.SaveChanges();
        }
    }
}