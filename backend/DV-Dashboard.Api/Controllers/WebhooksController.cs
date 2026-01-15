using DvDashboard.Api.DTOs.Webhooks;
using DvDashboard.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DvDashboard.Api.Controllers;

[ApiController]
[Route("[controller]")]
[AllowAnonymous]
public class WebhooksController : Controller
{
    private readonly IPretixOrdersService pretixOrdersService;
    private readonly IEmailService emailService;

    private readonly string timImgUrl;
    private readonly string tobiasImgUrl;

    public WebhooksController(IPretixOrdersService pretixOrdersService, IEmailService emailService, IConfiguration configuration)
    {
        this.pretixOrdersService = pretixOrdersService;
        this.emailService = emailService;

        var emailSettings = configuration.GetSection("SMTP");
        var frontendUrl = configuration.GetValue<string>("FrontendUrl");
        timImgUrl = $"{frontendUrl}/helfendenmanagement/tim.png";
        tobiasImgUrl = $"{frontendUrl}/helfendenmanagement/tobias.png";
    }

    [HttpPost("OrderPlaced")]
    public async Task<ActionResult> OrderPlaced([FromBody] PretixWebhookRequest request)
    {
        if(request.Action != "pretix.event.order.placed")
        {
            return Ok();
        }

        var order = await pretixOrdersService.GetOrderByOrderCodeAsync(request.Code);

        if(order != null)
        {
            var position = order.Positions.FirstOrDefault(p => p.Item == 5);

            if (position != null)
            {
                var email = order.Email;
                var firstName = position.AttendeeNameParts["given_name"];

                var subject = "[PRISMA 2025] Herzlich Willkommen im Helfenden-Team!";
                var body = $@"<p>Hallo {firstName},</p>
                    <p>toll, dass du dich für PRISMA 2025 angemeldet hast und unser Team als Projekthelfende*r unterstützt. Über deine Anmeldung freuen wir uns sehr.</p>
                    <p>Im Vorfeld wird das Helfendenmanagement von uns, Tim und Tobias, geplant und organisiert. Zum Beispiel wissen wir heute schon, dass alle Helfenden in einem Helfer-Dorf oder in Ihrer DV schlafen können. 
                        Du darfst gerne ein eigenes Zelt mitbringen (wir bitten dich platzsparend zu planen) oder wir stellen dir eine Jurte zur Verfügung, welche du dir mit anderen Helfenden teilen wirst. 
                        Konkrete Informationen wie z.B. eine Packliste oder ein Tätigkeitsfeld werden wir dir im Vorfeld von PRISMA zukommen lassen. 
                        Weiterhin möchten wir es ermöglichen, dass das Lager für dich zu etwas ganz Besonderem wird. Das bedeutet für dich: Hast du etwas das du uns schon im Vorfeld mit auf den Weg geben möchtest? 
                        Ein Must-have oder ein No-go? Wir freuen uns über Feedback von dir! Bei Sorgen, Ideen oder Nöten schreib uns gerne eine E-Mail an <a href='mailto:helfende@prisma2025.de'>helfende@prisma2025.de</a></p> 
                        <p>Wir freuen uns auf ein tolles PRISMA mit dir. Du machst das möglich, dafür danken wir dir!</>
                        <p>Liebe Grüße und Gut Pfad<br /> Tim und Tobias</p>
                        <img src='{timImgUrl}' alt='Tim' style='max-height: 100px;'>
                        <img src= '{tobiasImgUrl}' alt ='Tobias' style='max-height: 100px;'>";
                try
                {
                    await emailService.SendEmailAsync(email, subject, body);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed to send an email to {email}.", ex);
                }
            }
        }

        return Ok();
    }
}
