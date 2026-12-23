using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Entities;

namespace TicketBooking.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Events.AnyAsync()) return;

        var venue = new Venue
        {
            Name = "Arena",
            Address = "Main street 1"
        };
        var concert = new Event()
        {
            VenueId = venue.Id,
            Name = "Rock Concert",
            StartsAt = DateTimeOffset.UtcNow.AddDays(30)
        };
        db.AddRange(venue, concert);
        db.Add(new User()
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            PasswordHash = "not-used-yet"
        });


        for (int i = 1; i <= 5; i++)
        {
            var row = new Row()
            {
                VenueId = venue.Id,
                Number = i
            };
            db.Add(row);

            for (int j = 1; j <= 10; j++)
            {
                var seat = new Seat()
                {
                    RowId = row.Id,
                    Number = j
                };
                var price = 6000 - i * 1000;
                db.AddRange(seat, new EventSeat(concert.Id, seat.Id, price));
            }
        }

        await db.SaveChangesAsync();
    }
}