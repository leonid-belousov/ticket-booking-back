using System.Net;
using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Utils;
using QRCoder;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.Infrastructure.Services;

public class TicketEmailService(AppDbContext db, IConfiguration configuration)
{
    public async Task SendAsync(Guid bookingId, CancellationToken ct)
    {
        var tickets = await (
            from item in db.BookingItems
            where item.BookingId == bookingId
            join ticket in db.Tickets on item.Id equals ticket.BookingItemId
            join eventSeat in db.EventSeats on item.EventSeatId equals eventSeat.Id
            join seat in db.Seats on eventSeat.SeatId equals seat.Id
            join row in db.Rows on seat.RowId equals row.Id
            join ev in db.Events on eventSeat.EventId equals ev.Id
            join booking in db.Bookings on item.BookingId equals booking.Id
            join user in db.Users on booking.UserId equals user.Id
            orderby row.Number, seat.Number
            select new
            {
                user.Email,
                user.FirstName,
                EventName = ev.Name,
                ev.StartsAt,
                Row = row.Number,
                Seat = seat.Number,
                ticket.QrCode
            }).ToListAsync(ct);

        if (tickets.Count == 0)
            throw new InvalidOperationException($"No tickets for booking {bookingId}");

        var first = tickets[0];
        var body = new BodyBuilder();
        var html = new StringBuilder(
            $"<p>Здравствуйте, {WebUtility.HtmlEncode(first.FirstName)}!</p>" +
            $"<h2>{WebUtility.HtmlEncode(first.EventName)}</h2>" +
            $"<p>{first.StartsAt:dd.MM.yyyy HH:mm} UTC</p>"
        );

        foreach (var ticket in tickets)
        {
            var png = PngByteQRCodeHelper.GetQRCode(ticket.QrCode, QRCodeGenerator.ECCLevel.Q, 8);
            var image = body.LinkedResources.Add($"{ticket.QrCode}.png", png);
            image.ContentId = MimeUtils.GenerateMessageId();
            html.Append(
                $"<p>Ряд {ticket.Row}, место {ticket.Seat}</p>" +
                $"<img src=\"cid:{image.ContentId}\" alt=\"QR-код билета\">"
            );

            body.HtmlBody = html.ToString();

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(configuration["Smtp:From"]!));
            message.To.Add(MailboxAddress.Parse(first.Email));
            message.Subject = $"Ваши билеты: {first.EventName}";
            message.Body = body.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(configuration["Smtp:Host"]!,
                int.Parse(configuration["Smtp:Port"]!),
                SecureSocketOptions.None,
                ct);
            await smtp.SendAsync(message, ct);
            await smtp.DisconnectAsync(true, ct);
        }
    }
}