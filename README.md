**Outreach Pipeline System**

Overview

Outreach Pipeline System is a .NET 8 console application that automates the process of lead discovery and email outreach.

The application accepts a company domain as input, discovers relevant contacts using the Prospeo API, enriches contact information to retrieve verified email addresses, and sends outreach emails using the Brevo API.

Features
- Search contacts using a company domain
- Retrieve decision makers and employee information
- Enrich contact data with verified email addresses
- Automated outreach email delivery
- Integration with external APIs
- Modular service-based architecture
- Exception handling and validation

Technologies Used
- C#
- .NET 8
- Prospeo API
- Brevo API
- Newtonsoft.Json
- Microsoft.Extensions.Configuration

Architecture
Company Domain -> Prospeo Search API -> Contact Discovery -> Prospeo Enrich API -> Verified Email Retrieval -> Brevo Email API -> Email Delivery

Project Structure
Models
Services
Program.cs
appsettings.json

Workflow
1. Enter Company Domain
2. Contact Discovery
3. Contact Enrichment
4. Email Outreach

Setup Instructions
1. Install .NET 8 SDK
2. Create Prospeo and Brevo accounts
3. Add API keys in appsettings.json
4. Run: dotnet run

Author
Nachiket
Domain: nkautomation.online
