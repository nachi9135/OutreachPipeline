using System.Text;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace OutreachPipeline.Services;

public class BrevoService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public BrevoService(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _apiKey = configuration["Brevo:ApiKey"];
    }

    public async Task<string> SendEmail(
        string toEmail,
        string toName)
    {
        var requestBody = new
        {
            sender = new
            {
                name = "Nachiket",
                email = "nachiket@nkautomation.online"
            },
            to = new[]
            {
                new
                {
                    email = toEmail,
                    name = toName
                }
            },
            subject = $"Potential Collaboration Opportunity",

            htmlContent = $@"
                <h2>Hello {toName},</h2>

                <p>
                I hope you're doing well.
                </p>

                <p>
                I came across your profile while researching professionals in your organization and was impressed by your experience.
                </p>

                <p>
                I would love to connect and explore potential collaboration opportunities.
                </p>

                <p>
                Looking forward to hearing from you.
                </p>

                <p>
                Best Regards,<br/>
                Nachiket<br/>
                nkautomation.online
                </p>"
    };

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.brevo.com/v3/smtp/email");

        request.Headers.Add("api-key", _apiKey);

        request.Content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json");

        var response =
            await _httpClient.SendAsync(request);

        return await response.Content.ReadAsStringAsync();
    }
}