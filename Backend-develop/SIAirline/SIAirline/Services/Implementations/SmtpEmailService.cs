using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using SIAirline.Models;
using SIAirline.Services.Interfaces;
using System.Globalization;
using System.Net;
using System.Text;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<EmailSettings> emailSettings, ILogger<SmtpEmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;

        if (string.IsNullOrEmpty(_emailSettings.SmtpServer))
        {
            _logger.LogWarning("SMTP Server nije konfigurisan u appsettings.json pod sekcijom EmailSettings.");
        }
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink)
    {
        try
        {
            var email = new MimeMessage();
            _logger.LogInformation(_emailSettings.SmtpServer);

            email.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromAddress));

            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "SIAir - Password Recovery";

            email.Body = new TextPart(TextFormat.Html)
            {
                Text = $@"
                <!DOCTYPE html>
                <html lang=""en"">
                <head>
                    <meta charset=""UTF-8"">
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                    <title>Password Reset</title>
                    <style>
                        body {{
                            margin: 0;
                            padding: 0;
                            font-family: Arial, Helvetica, sans-serif;
                            font-size: 16px;
                            line-height: 1.6;
                            color: #333333;
                            background-color: #f4f4f4;
                        }}
                        .container {{
                            max-width: 600px;
                            margin: 20px auto;
                            padding: 30px;
                            background-color: #ffffff;
                            border: 1px solid #dddddd;
                            border-radius: 8px;
                        }}
                        .header {{
                            text-align: center;
                            margin-bottom: 30px;
                            border-bottom: 1px solid #eeeeee;
                            padding-bottom: 20px;
                        }}
                        .header h2 {{
                            margin: 0;
                            color: #0056b3;
                        }}
                        .content p {{
                            margin-bottom: 15px;
                        }}
                        .button-container {{
                            text-align: center;
                            margin: 30px 0;
                        }}
                        a.button {{
                            display: inline-block;
                            padding: 12px 25px;
                            background-color: #007bff;
                            color: #ffffff !important;
                            text-decoration: none;
                            border-radius: 5px;
                            font-weight: bold;
                            border: none;
                            cursor: pointer;
                        }}
                        a.button:hover {{
                            background-color: #0056b3;
                        }}
                        .footer {{
                            text-align: center;
                            margin-top: 30px;
                            font-size: 12px;
                            color: #888888;
                            border-top: 1px solid #eeeeee;
                            padding-top: 20px;
                        }}
                        hr {{
                          border: none;
                          border-top: 1px solid #eeeeee;
                          margin: 20px 0;
                        }}
                    </style>
                </head>
                <body>
                    <div class=""container"">
                        <div class=""header"">
                            <h2>SIAir Password Reset</h2>
                        </div>
                        <div class=""content"">
                            <p>Hello {userName ?? "user"},</p>
                            <p>You requested a password reset for your SIAir account.</p>
                            <p>Please click the button below to set a new password. This link is valid for <strong>1 hour</strong>.</p>
                        </div>
                        <div class=""button-container"">
                            <a href='{resetLink}' class='button' target='_blank'>Reset Password</a>
                        </div>
                        <div class=""content"">
                             <p>If you did not request a password reset, please ignore this email or contact support if you suspect suspicious activity.</p>
                        </div>
                        <div class=""footer"">
                            <p>Thank you,<br/>Your SIAir Team</p>
                            <p>© {DateTime.Now.Year} SIAir. All rights reserved.</p>
                        </div>
                    </div>
                </body>
    </html>"
            };


            using var smtp = new SmtpClient();

            _logger.LogInformation("Pokušaj spajanja na SMTP server: {Server}:{Port}", _emailSettings.SmtpServer, _emailSettings.SmtpPort);

            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);

            _logger.LogInformation("Pokušaj autentifikacije s korisnikom: {Username}", _emailSettings.SmtpUsername);
            await smtp.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);

            _logger.LogInformation("Slanje emaila na: {Recipient}", toEmail);
            await smtp.SendAsync(email);
            _logger.LogInformation("Email uspješno poslan na: {Recipient}", toEmail);

            await smtp.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Greška prilikom slanja emaila za poništavanje lozinke na {RecipientEmail}", toEmail);

        }
    }

    public async Task SendBookingConfirmationEmailAsync(string toEmail, BookingDetails bookingDetails, string manageBookingUrl)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            _logger.LogError("Attempting to send confirmation email without a valid recipient email address.");
            throw new ArgumentNullException(nameof(toEmail), "Recipient email address cannot be empty.");
        }
        if (bookingDetails == null)
        {
            _logger.LogError("Attempting to send booking confirmation email without data (bookingDetails is null) to {RecipientEmail}", toEmail);
            throw new ArgumentNullException(nameof(bookingDetails), "Booking details cannot be null.");
        }
        if (bookingDetails.Passengers == null || !bookingDetails.Passengers.Any())
        {
            _logger.LogError("Attempting to send booking confirmation email without passenger data for ref {BookingRef} to {RecipientEmail}", bookingDetails.BookingReference, toEmail);
            throw new ArgumentException("Passenger list cannot be empty.", nameof(bookingDetails.Passengers));
        }
        if (string.IsNullOrWhiteSpace(manageBookingUrl) || !Uri.TryCreate(manageBookingUrl, UriKind.Absolute, out _))
        {
            _logger.LogWarning("Manage booking URL ('{ManageBookingUrl}') is invalid or was not provided for email to {RecipientEmail} (Ref: {BookingRef}). Using '#' as fallback.", manageBookingUrl, toEmail, bookingDetails.BookingReference);
            manageBookingUrl = "#";
        }
        _logger.LogInformation("Preparing to send confirmation email for Ref: {BookingRef} to {RecipientEmail}", bookingDetails.BookingReference, toEmail);

        try
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                _emailSettings.FromName ?? "SIAirline Support",
                _emailSettings.FromAddress
             ));

            email.To.Add(MailboxAddress.Parse(toEmail));

            email.Subject = $"Your SIAirline Booking is Confirmed";

            var cultureInfo = new CultureInfo("en-IE");
            string dateFormat = "dddd, MMMM dd, yyyy";
            string timeFormat = "hh:mm tt";

            // --- Generate Passenger List HTML ---
            var passengerListHtml = new StringBuilder();
            passengerListHtml.Append("<table role='presentation' style='width:100%; border-collapse: collapse; margin-top: 10px;'>");
            passengerListHtml.Append("<thead><tr>");
            passengerListHtml.Append("<th style='padding: 10px 5px; text-align: left; border-bottom: 1px solid #dddddd; font-size: 14px; color: #333333; font-weight: bold;'>Passenger</th>");
            passengerListHtml.Append("<th style='padding: 10px 5px; text-align: left; border-bottom: 1px solid #dddddd; font-size: 14px; color: #333333; font-weight: bold;'>Assigned Seat</th>");
            passengerListHtml.Append("</tr></thead><tbody>");
            foreach (var passenger in bookingDetails.Passengers)
            {
                passengerListHtml.Append("<tr>");
                passengerListHtml.Append($"<td style='padding: 8px 5px; border-bottom: 1px solid #eeeeee; font-size: 15px;'>{WebUtility.HtmlEncode(passenger.CombinedName ?? "N/A")}</td>");
                passengerListHtml.Append($"<td style='padding: 8px 5px; border-bottom: 1px solid #eeeeee; font-size: 15px;'>{WebUtility.HtmlEncode(passenger.SeatDesignation ?? "Not assigned")}</td>");
                passengerListHtml.Append("</tr>");
            }
            passengerListHtml.Append("</tbody></table>");

            var bodyBuilder = new StringBuilder();

            bodyBuilder.Append($@"
<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
<title>Your Flight Confirmation - {WebUtility.HtmlEncode(bookingDetails.BookingReference)}</title>
<style>
    /* Basic Reset & Body */
    body, table, td, a {{ -webkit-text-size-adjust: 100%; -ms-text-size-adjust: 100%; }}
    table, td {{ mso-table-lspace: 0pt; mso-table-rspace: 0pt; }}
    img {{ -ms-interpolation-mode: bicubic; border: 0; height: auto; line-height: 100%; outline: none; text-decoration: none; }}
    table {{ border-collapse: collapse !important; }}
    body {{ height: 100% !important; margin: 0 !important; padding: 0 !important; width: 100% !important; font-family: Arial, 'Helvetica Neue', Helvetica, sans-serif; font-size: 16px; line-height: 1.6; color: #333333; background-color: #f4f4f4; }}

    /* Container */
    .email-container {{
        max-width: 600px;
        margin: 20px auto;
        background-color: #ffffff;
        border: 1px solid #dddddd;
        border-radius: 8px;
        overflow: hidden;
        box-shadow: 0 4px 8px rgba(0,0,0,0.1);
    }}

    /* Header */
    .header {{
        background-color: #004a99; /* Slightly lighter, more vibrant blue */
        color: #ffffff;
        padding: 30px 20px;
        text-align: center;
        border-bottom: 4px solid #f7a800; /* Accent color (e.g., orange/gold) */
    }}
    .header h1 {{
        margin: 0;
        font-size: 26px;
        font-weight: bold;
        letter-spacing: 0.5px;
    }}
     /* Optional Logo Placeholder Styling */
    .airline-logo img {{ max-height: 45px; margin-bottom: 15px; }}

    /* Content Area */
    .content {{ padding: 30px 35px; }}
    .content h2 {{
        color: #004a99;
        margin-top: 0;
        margin-bottom: 20px;
        font-size: 22px;
        border-bottom: 2px solid #eeeeee;
        padding-bottom: 10px;
        font-weight: bold;
    }}
    .greeting {{ margin-bottom: 25px; font-size: 17px; }}
    .paragraph {{ margin-bottom: 15px; }}

    /* Booking Reference Box */
    .booking-ref {{
        text-align: center;
        margin-bottom: 30px;
        font-size: 15px;
        color: #555555;
        background-color: #eef6ff; /* Light blue background */
        padding: 15px;
        border-radius: 6px;
        border: 1px solid #cce0ff; /* Slightly darker blue border */
    }}
    .booking-ref strong {{
        font-size: 18px;
        color: #004a99;
        display: block;
        margin-top: 5px;
        font-weight: bold;
        letter-spacing: 1px;
    }}

    /* Flight Summary Table */
    .flight-summary table {{ width: 100%; margin-bottom: 25px; }}
    .flight-summary td {{ padding: 12px 0; vertical-align: top; font-size: 15px; }}
    .flight-summary .label {{ font-weight: bold; color: #555; display: block; margin-bottom: 4px; font-size: 13px; text-transform: uppercase; }}
    .flight-summary .airport-code {{ font-size: 22px; color: #004a99; display: block; margin-bottom: 5px; font-weight: bold; }}
    .flight-summary .details {{ font-size: 15px; color: #333333; line-height: 1.5; }}
    .flight-summary .details strong {{ color: #111111; }}
    .flight-direction {{ text-align: center; font-size: 28px; color: #cccccc; padding: 10px 10px; vertical-align: middle !important; width: 10%; font-weight: bold; }} /* Arrow */
    .flight-info {{
        margin-top: 20px;
        padding-top: 15px;
        border-top: 1px dashed #cccccc;
        font-size: 14px; color: #555555;
    }}
     .flight-info strong {{ color: #333333; }}

    /* Separator */
    .separator {{ border-top: 1px solid #eeeeee; margin: 30px 0; }}

    /* Passengers Section */
    .passengers {{ margin-bottom: 25px; }}
    /* Passenger table styling is mostly inline via StringBuilder */

    /* Price Summary */
    .price-summary {{
        text-align: right;
        margin-top: 30px;
        padding-top: 20px;
        border-top: 2px solid #eeeeee;
    }}
    .price-summary span {{ font-size: 16px; color: #555; }}
    .price-summary strong {{
        font-size: 20px;
        color: #004a99; /* Match header blue */
        font-weight: bold;
        margin-left: 10px;
    }}

    /* Call to Action Button */
    .actions {{ text-align: center; margin: 35px 0 25px 0; }}
    a.button, .button a {{ /* Target both scenarios */
        display: inline-block;
        padding: 14px 30px;
        background-color: #f7a800; /* Accent color */
        color: #000000 !important; /* Dark text on bright button */
        text-decoration: none !important;
        border-radius: 5px;
        font-weight: bold;
        font-size: 16px;
        border: none;
        cursor: pointer;
        transition: background-color 0.2s ease, box-shadow 0.2s ease;
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }}
    a.button:hover, .button a:hover {{
        background-color: #e69500; /* Darker shade on hover */
        color: #000000 !important;
        box-shadow: 0 4px 8px rgba(0,0,0,0.15);
    }}

    /* Important Info Box */
    .important-info {{
        background-color: #fff8e1; /* Light yellow */
        border-left: 5px solid #ffc107; /* Amber */
        padding: 15px 20px;
        margin-top: 25px;
        font-size: 14px;
        color: #594f31; /* Darker text for readability */
        border-radius: 0 4px 4px 0; /* Rounded corners on right */
    }}
    .important-info strong {{ color: #bf8f00; }}

    /* Footer */
    .footer {{
        background-color: #eeeeee;
        padding: 25px;
        text-align: center;
        font-size: 13px;
        color: #777777;
        border-top: 1px solid #dddddd;
    }}
    .footer a {{ color: #004a99; text-decoration: none; font-weight: bold; }}
    .footer a:hover {{ text-decoration: underline; }}
    .footer p {{ margin: 5px 0; }}

</style>
</head>
<body>
<center style=""width: 100%; background-color: #f4f4f4;""> <!-- Email client background color override -->
<div class=""email-container"">
    <!-- Header -->
    <div class=""header"">
        <!-- Optional Logo -->
        <div class=""airline-logo""><img src=""https://www.pngkey.com/png/full/152-1525248_airplane-clipart-logo-flight-logo-clipart.png"" alt=""SIAir Logo""></div> 
        <h1>Your flight is confirmed!</h1>
    </div>

    <!-- Content -->
    <div class=""content"">
        <p class=""greeting"">Dear {WebUtility.HtmlEncode(bookingDetails.PrimaryPassengerName)},</p>
        <p class=""paragraph"">Thank you for choosing SIAirline. We are pleased to confirm the details of your upcoming flight booking. Please review the information below carefully.</p>

        <!-- Flight Details -->
        <h2>Flight Details</h2>
        <div class=""flight-summary"">
            <table role=""presentation"" style=""width: 100%; border-collapse: collapse;"">
                <tr>
                    <!-- Departure -->
                    <td style=""width: 45%; padding-right: 5%; vertical-align: top;"">
                        <span class=""label"">From</span>
                        <span class=""airport-code"">{WebUtility.HtmlEncode(bookingDetails.DepartureAirportCode ?? "N/A")}</span>
                        <span class=""details"">{WebUtility.HtmlEncode(bookingDetails.DepartureAirportName ?? "N/A")}</span><br>
                        <span class=""details"">{bookingDetails.DepartureTime.ToString(dateFormat, cultureInfo)}</span><br>
                        <span class=""details"">Departure: <strong>{bookingDetails.DepartureTime.ToString(timeFormat, cultureInfo)}</strong></span>
                    </td>
                    <!-- Arrow -->
                    <td class=""flight-direction"" style=""width: 10%; vertical-align: middle !important;"">→</td>
                    <!-- Arrival -->
                    <td style=""width: 45%; text-align: right; vertical-align: top;"">
                        <span class=""label"">To</span>
                        <span class=""airport-code"">{WebUtility.HtmlEncode(bookingDetails.ArrivalAirportCode ?? "N/A")}</span>
                        <span class=""details"">{WebUtility.HtmlEncode(bookingDetails.ArrivalAirportName ?? "N/A")}</span><br>
                        <span class=""details"">{bookingDetails.ArrivalTime.ToString(dateFormat, cultureInfo)}</span><br>
                        <span class=""details"">Arrival: <strong>{bookingDetails.ArrivalTime.ToString(timeFormat, cultureInfo)}</strong></span>
                    </td>
                </tr>
                 <tr>
                    <td colspan=""3"" class=""flight-info"">
                       Flight Number: <strong>{WebUtility.HtmlEncode(bookingDetails.FlightNumber ?? "N/A")}</strong>  |  Class: <strong>{WebUtility.HtmlEncode(bookingDetails.TravelClass ?? "N/A")}</strong>
                    </td>
                 </tr>
            </table>
        </div>

        <div class=""separator""></div>

        <!-- Passengers -->
        <h2>Passengers & Seats</h2>
        <div class=""passengers"">
            {passengerListHtml.ToString()}
        </div>

        <!-- Price Summary -->
        <div class=""price-summary"">
             <span>Total Price:</span> <strong>{bookingDetails.TotalPrice.ToString("C", cultureInfo)} {WebUtility.HtmlEncode(bookingDetails.Currency)}</strong>
        </div>

        <!-- Call to Action -->
        <div class=""actions"">
            <a href=""{manageBookingUrl}"" class=""button"" target=""_blank"">Manage Your Booking</a>
        </div>

         <!-- Important Information -->
         <div class=""important-info"">
            <strong>Important:</strong> Please verify all travel document requirements (passport, visa) for your destination well in advance. We recommend arriving at the airport at least 2 hours before domestic flights and 3 hours before international flights. Online check-in typically opens 24-48 hours before departure.
        </div>

    </div>

    <!-- Footer -->
    <div class=""footer"">
        <p>This is an automated message. Please do not reply directly to this email.</p>
        <p>Need help? <a href=""#"">Contact Support</a> | <a href=""#"">Visit our FAQ</a> | <a href=""#"">Privacy Policy</a></p>
        <p>© {DateTime.Now.Year} SIAirline. All rights reserved.</p>
        <p>{WebUtility.HtmlEncode(_emailSettings.FromName ?? "SIAirline")}</p>
    </div>
</div>
</center>
</body>
</html>");
            email.Body = new TextPart(TextFormat.Html) { Text = bodyBuilder.ToString() };
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Failed to send confirmation email - missing data: {ErrorMessage}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to send confirmation email - invalid data: {ErrorMessage}", ex.Message);
            throw;
        }
        catch (SmtpCommandException ex)
        {
            _logger.LogError(ex, "SMTP Command Error sending confirmation to {Recipient}. Status: {StatusCode}, Mailbox: {Mailbox}", toEmail, ex.StatusCode, ex.Mailbox);
            throw new InvalidOperationException($"Error communicating with the SMTP server: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "General error sending booking confirmation email to {RecipientEmail} (Ref: {BookingRef})", toEmail, bookingDetails?.BookingReference);
            throw new InvalidOperationException($"An unexpected error occurred while sending the email: {ex.Message}", ex);
        }
    }

    public async Task SendFlightCancellationEmailAsync(string toEmail, BookingDetails flightDetails)
    {
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            _logger.LogError("Attempting to send cancellation email without a valid recipient email address.");
            throw new ArgumentNullException(nameof(toEmail), "Recipient email address cannot be empty.");
        }

        if (flightDetails == null)
        {
            _logger.LogError("Attempting to send cancellation email without flight details to {RecipientEmail}", toEmail);
            throw new ArgumentNullException(nameof(flightDetails), "Flight details cannot be null.");
        }

        try
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                _emailSettings.FromName ?? "SIAirline Support",
                _emailSettings.FromAddress
            ));

            email.To.Add(MailboxAddress.Parse(toEmail));

            email.Subject = $"IMPORTANT: Your SIAirline Flight {flightDetails.FlightNumber} Has Been Cancelled";

            var cultureInfo = new CultureInfo("en-IE");
            string dateFormat = "dddd, MMMM dd, yyyy";
            string timeFormat = "hh:mm tt";

            string emailBody = $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
<title>Flight Cancellation - {WebUtility.HtmlEncode(flightDetails.FlightNumber)}</title>
<style>
    /* Basic Reset & Body */
    body, table, td, a {{ -webkit-text-size-adjust: 100%; -ms-text-size-adjust: 100%; }}
    table, td {{ mso-table-lspace: 0pt; mso-table-rspace: 0pt; }}
    img {{ -ms-interpolation-mode: bicubic; border: 0; height: auto; line-height: 100%; outline: none; text-decoration: none; }}
    table {{ border-collapse: collapse !important; }}
    body {{ height: 100% !important; margin: 0 !important; padding: 0 !important; width: 100% !important; font-family: Arial, 'Helvetica Neue', Helvetica, sans-serif; font-size: 16px; line-height: 1.6; color: #333333; background-color: #f4f4f4; }}

    /* Container */
    .email-container {{
        max-width: 600px;
        margin: 20px auto;
        background-color: #ffffff;
        border: 1px solid #dddddd;
        border-radius: 8px;
        overflow: hidden;
        box-shadow: 0 4px 8px rgba(0,0,0,0.1);
    }}

    /* Header */
    .header {{
        background-color: #b30000; /* Changed to red for cancellation */
        color: #ffffff;
        padding: 30px 20px;
        text-align: center;
        border-bottom: 4px solid #f7a800; /* Accent color (e.g., orange/gold) */
    }}
    .header h1 {{
        margin: 0;
        font-size: 26px;
        font-weight: bold;
        letter-spacing: 0.5px;
    }}
     /* Optional Logo Placeholder Styling */
    .airline-logo img {{ max-height: 45px; margin-bottom: 15px; }}

    /* Content Area */
    .content {{ padding: 30px 35px; }}
    .content h2 {{
        color: #b30000; /* Red for cancellation notice */
        margin-top: 0;
        margin-bottom: 20px;
        font-size: 22px;
        border-bottom: 2px solid #eeeeee;
        padding-bottom: 10px;
        font-weight: bold;
    }}
    .greeting {{ margin-bottom: 25px; font-size: 17px; }}
    .paragraph {{ margin-bottom: 15px; }}

    /* Booking Reference Box */
    .booking-ref {{
        text-align: center;
        margin-bottom: 30px;
        font-size: 15px;
        color: #555555;
        background-color: #ffebeb; /* Light red background */
        padding: 15px;
        border-radius: 6px;
        border: 1px solid #ffcccc; /* Slightly darker red border */
    }}
    .booking-ref strong {{
        font-size: 18px;
        color: #b30000;
        display: block;
        margin-top: 5px;
        font-weight: bold;
        letter-spacing: 1px;
    }}

    /* Flight Summary Table */
    .flight-summary table {{ width: 100%; margin-bottom: 25px; }}
    .flight-summary td {{ padding: 12px 0; vertical-align: top; font-size: 15px; }}
    .flight-summary .label {{ font-weight: bold; color: #555; display: block; margin-bottom: 4px; font-size: 13px; text-transform: uppercase; }}
    .flight-summary .airport-code {{ font-size: 22px; color: #b30000; display: block; margin-bottom: 5px; font-weight: bold; }}
    .flight-summary .details {{ font-size: 15px; color: #333333; line-height: 1.5; }}
    .flight-summary .details strong {{ color: #111111; }}
    .flight-direction {{ text-align: center; font-size: 28px; color: #cccccc; padding: 10px 10px; vertical-align: middle !important; width: 10%; font-weight: bold; }} /* Arrow */
    .flight-info {{
        margin-top: 20px;
        padding-top: 15px;
        border-top: 1px dashed #cccccc;
        font-size: 14px; color: #555555;
    }}
     .flight-info strong {{ color: #333333; }}

    /* Separator */
    .separator {{ border-top: 1px solid #eeeeee; margin: 30px 0; }}

    /* Passengers Section */
    .passengers {{ margin-bottom: 25px; }}
    /* Passenger table styling is mostly inline via StringBuilder */

    /* Price Summary */
    .price-summary {{
        text-align: right;
        margin-top: 30px;
        padding-top: 20px;
        border-top: 2px solid #eeeeee;
    }}
    .price-summary span {{ font-size: 16px; color: #555; }}
    .price-summary strong {{
        font-size: 20px;
        color: #b30000; /* Match header red */
        font-weight: bold;
        margin-left: 10px;
    }}

    /* Call to Action Button */
    .actions {{ text-align: center; margin: 35px 0 25px 0; }}
    a.button, .button a {{ /* Target both scenarios */
        display: inline-block;
        padding: 14px 30px;
        background-color: #f7a800; /* Accent color */
        color: #000000 !important; /* Dark text on bright button */
        text-decoration: none !important;
        border-radius: 5px;
        font-weight: bold;
        font-size: 16px;
        border: none;
        cursor: pointer;
        transition: background-color 0.2s ease, box-shadow 0.2s ease;
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }}
    a.button:hover, .button a:hover {{
        background-color: #e69500; /* Darker shade on hover */
        color: #000000 !important;
        box-shadow: 0 4px 8px rgba(0,0,0,0.15);
    }}

    /* Important Info Box */
    .important-info {{
        background-color: #fff8e1; /* Light yellow */
        border-left: 5px solid #ffc107; /* Amber */
        padding: 15px 20px;
        margin-top: 25px;
        font-size: 14px;
        color: #594f31; /* Darker text for readability */
        border-radius: 0 4px 4px 0; /* Rounded corners on right */
    }}
    .important-info strong {{ color: #bf8f00; }}

    /* Footer */
    .footer {{
        background-color: #eeeeee;
        padding: 25px;
        text-align: center;
        font-size: 13px;
        color: #777777;
        border-top: 1px solid #dddddd;
    }}
    .footer a {{ color: #b30000; text-decoration: none; font-weight: bold; }}
    .footer a:hover {{ text-decoration: underline; }}
    .footer p {{ margin: 5px 0; }}

</style>
</head>
<body>
<center style=""width: 100%; background-color: #f4f4f4;""> <!-- Email client background color override -->
<div class=""email-container"">
    <!-- Header -->
    <div class=""header"">
        <!-- Optional Logo -->
        <div class=""airline-logo""><img src=""https://www.pngkey.com/png/full/152-1525248_airplane-clipart-logo-flight-logo-clipart.png"" alt=""SIAir Logo""></div> 
        <h1>Flight Cancellation Notice</h1>
    </div>

    <!-- Content -->
    <div class=""content"">
        <p class=""greeting"">Dear {WebUtility.HtmlEncode(flightDetails.PrimaryPassengerName ?? "Customer")},</p>
        <p class=""paragraph"">We regret to inform you that your upcoming SIAirline flight has been <strong>cancelled</strong>. We sincerely apologize for any inconvenience this may cause to your travel plans.</p>

        <!-- Flight Details -->
        <h2>Cancelled Flight Details</h2>
        <div class=""flight-summary"">
            <table role=""presentation"" style=""width: 100%; border-collapse: collapse;"">
                <tr>
                    <!-- Departure -->
                    <td style=""width: 45%; padding-right: 5%; vertical-align: top;"">
                        <span class=""label"">From</span>
                        <span class=""airport-code"">{WebUtility.HtmlEncode(flightDetails.DepartureAirportCode ?? "N/A")}</span>
                        <span class=""details"">{WebUtility.HtmlEncode(flightDetails.DepartureAirportName ?? "N/A")}</span><br>
                        <span class=""details"">{flightDetails.DepartureTime.ToString(dateFormat, cultureInfo)}</span><br>
                        <span class=""details"">Departure: <strong>{flightDetails.DepartureTime.ToString(timeFormat, cultureInfo)}</strong></span>
                    </td>
                    <!-- Arrow -->
                    <td class=""flight-direction"" style=""width: 10%; vertical-align: middle !important;"">→</td>
                    <!-- Arrival -->
                    <td style=""width: 45%; text-align: right; vertical-align: top;"">
                        <span class=""label"">To</span>
                        <span class=""airport-code"">{WebUtility.HtmlEncode(flightDetails.ArrivalAirportCode ?? "N/A")}</span>
                        <span class=""details"">{WebUtility.HtmlEncode(flightDetails.ArrivalAirportName ?? "N/A")}</span><br>
                        <span class=""details"">{flightDetails.ArrivalTime.ToString(dateFormat, cultureInfo)}</span><br>
                        <span class=""details"">Arrival: <strong>{flightDetails.ArrivalTime.ToString(timeFormat, cultureInfo)}</strong></span>
                    </td>
                </tr>
                 <tr>
                    <td colspan=""3"" class=""flight-info"">
                       Flight Number: <strong>{WebUtility.HtmlEncode(flightDetails.FlightNumber ?? "N/A")}</strong>  |  Class: <strong>{WebUtility.HtmlEncode(flightDetails.TravelClass ?? "N/A")}</strong>
                    </td>
                 </tr>
            </table>
        </div>

        <!-- Options Section -->
        <h2>Your Options</h2>
        <p>You have the following options:</p>
        <ol style=""margin-left: 25px; margin-bottom: 25px;"">
            <li style=""margin-bottom: 10px;"">Request a <strong>full refund</strong> of your ticket price</li>
            <li style=""margin-bottom: 10px;"">Rebook on an alternative flight (subject to availability)</li>
            <li style=""margin-bottom: 10px;"">Contact our customer service for additional assistance</li>
        </ol>

        <!-- Call to Action -->
        <div class=""actions"">
            <a href=""#"" class=""button"" target=""_blank"">Manage Your Options</a>
        </div>

         <!-- Important Information -->
         <div class=""important-info"">
            <strong>Important:</strong> We understand this cancellation may cause significant inconvenience. Our customer service team is available 24/7 to assist you with rebooking or refund options. For fastest service, please use our online tools or contact us at support@siairline.com.
        </div>

    </div>

    <!-- Footer -->
    <div class=""footer"">
        <p>This is an automated message. Please do not reply directly to this email.</p>
        <p>Need help? <a href=""#"">Contact Support</a> | <a href=""#"">Visit our FAQ</a> | <a href=""#"">Privacy Policy</a></p>
        <p>© {DateTime.Now.Year} SIAirline. All rights reserved.</p>
        <p>{WebUtility.HtmlEncode(_emailSettings.FromName ?? "SIAirline")}</p>
    </div>
</div>
</center>
</body>
</html>";



            email.Body = new TextPart(TextFormat.Html) { Text = emailBody };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Successfully sent cancellation notification to {RecipientEmail} for flight {FlightNumber}",
                toEmail, flightDetails.FlightNumber);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send cancellation email to {RecipientEmail} for flight {FlightNumber}",
                toEmail, flightDetails.FlightNumber);
            throw;
        }
    }

}