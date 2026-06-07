using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OutreachPipeline.Models;
using OutreachPipeline.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

try
{
    var prospeoService = new ProspeoService(configuration);

    Console.WriteLine("==================================");
    Console.WriteLine("     OUTREACH PIPELINE SYSTEM     ");
    Console.WriteLine("==================================");
    Console.WriteLine();

    Console.Write("Enter company domain: ");
    var domain = Console.ReadLine();

    var result = await prospeoService.SearchDecisionMakers(domain);

    var searchResponse =
        JsonConvert.DeserializeObject<SearchResponse>(result);

    if (searchResponse?.results?.Any() == true)
    {
        Console.WriteLine();
        Console.WriteLine("===== CONTACTS FOUND =====");

        foreach (var contact in searchResponse.results.Take(5))
        {
            Console.WriteLine();
            Console.WriteLine("===== CONTACT =====");

            Console.WriteLine(
                $"Name      : {contact.person.first_name} {contact.person.last_name}");

            Console.WriteLine(
                $"Role      : {contact.person.current_job_title}");

            Console.WriteLine(
                $"LinkedIn  : {contact.person.linkedin_url}");

            Console.WriteLine(
                $"Person Id : {contact.person.person_id}");
        }

        var firstPersonId =
            searchResponse.results.First().person.person_id;

        Console.WriteLine();
        Console.WriteLine("===== ENRICHING CONTACT =====");
        Console.WriteLine($"Person Id : {firstPersonId}");

        var enrichResult =
            await prospeoService.EnrichPerson(firstPersonId);

        var enrichResponse =
            JsonConvert.DeserializeObject<EnrichResponse>(enrichResult);

        Console.WriteLine();
        Console.WriteLine("===== VERIFIED CONTACT =====");

        Console.WriteLine(
            $"Name  : {enrichResponse.person.first_name} {enrichResponse.person.last_name}");

        Console.WriteLine(
            $"Role  : {enrichResponse.person.current_job_title}");

        Console.WriteLine(
            $"Email : {enrichResponse.person.email.email}");

        var brevoService =
            new BrevoService(configuration);

        Console.WriteLine();
        Console.WriteLine("===== SENDING EMAIL =====");

        var emailResult =
            await brevoService.SendEmail(
                enrichResponse.person.email.email,
                enrichResponse.person.first_name);

        Console.WriteLine();
        Console.WriteLine("===== EMAIL RESPONSE =====");
        Console.WriteLine(emailResult);
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine("No contacts found.");
    }
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine("===== ERROR =====");
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine();
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
}