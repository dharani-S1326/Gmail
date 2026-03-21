using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
using GmailApi.Models;

namespace GmailApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IConfiguration _config;

        public EmailController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.To))
                return BadRequest(new { success = false, message = "To email is required." });

            if (string.IsNullOrWhiteSpace(req.Subject))
                return BadRequest(new { success = false, message = "Subject is required." });

            string senderEmail = _config["EmailSettings:SenderEmail"] ?? "";
            string senderName  = _config["EmailSettings:SenderName"]  ?? "Dharani S";
            string appPassword = _config["EmailSettings:AppPassword"] ?? "";

            Console.WriteLine($"========================================");
            Console.WriteLine($"[SENDING] To: {req.To}");
            Console.WriteLine($"[SENDING] From: {senderEmail}");
            Console.WriteLine($"[SENDING] Subject: {req.Subject}");

            var mail = new MailMessage
            {
                From       = new MailAddress(senderEmail, senderName),
                Subject    = req.Subject,
                Body       = req.Message,
                IsBodyHtml = false
            };
            mail.To.Add(req.To);

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials           = new NetworkCredential(senderEmail, appPassword),
                EnableSsl             = true,
                UseDefaultCredentials = false,
                Timeout               = 15000
            };

            try
            {
                await smtp.SendMailAsync(mail);
                Console.WriteLine($"[SUCCESS] Email delivered to {req.To}");
                Console.WriteLine($"========================================");
                return Ok(new { success = true, message = $"Email sent to {req.To}" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAILED] {ex.Message}");
                Console.WriteLine($"========================================");
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
