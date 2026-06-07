using System.Text;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace OutreachPipeline.Services;

public class ProspeoService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public ProspeoService(IConfiguration configuration)
    {
        _httpClient = new HttpClient();
        _apiKey = configuration["Prospeo:ApiKey"];
    }

    public async Task<string> TestConnection()
    {
        var requestBody = new
        {
            only_verified_email = true,
            enrich_mobile = false,
            data = new
            {
                first_name = "John",
                last_name = "Doe",
                company_website = "intercom.com"
            }
        };

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.prospeo.io/enrich-person");

        request.Headers.Add("X-KEY", _apiKey);

        request.Content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.SendAsync(request);

        return await response.Content.ReadAsStringAsync();
    }
    public async Task<string> SearchDecisionMakers(string domain)
    {
        var requestBody = new
        {
            page = 1,
            filters = new
            {
                company = new
                {
                    websites = new
                    {
                        include = new[]
                {
                    domain
                }
                    }
                }
            }
        };

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.prospeo.io/search-person");

        request.Headers.Add("X-KEY", _apiKey);

        request.Content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.SendAsync(request);

        return await response.Content.ReadAsStringAsync();
    }
    public async Task<string> EnrichPerson(string personId)
    {
        var requestBody = new
        {
            only_verified_email = true,
            data = new
            {
                person_id = personId
            }
        };

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.prospeo.io/enrich-person");

        request.Headers.Add("X-KEY", _apiKey);

        request.Content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.SendAsync(request);

        return await response.Content.ReadAsStringAsync();
    }
}