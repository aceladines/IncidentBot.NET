using System;
using wiin.Services.Interfaces;

namespace wiin.Services;

public class IncidentService : IIncidentService
{
    public void ProcessIncident(string rawData)
    {
        // Implement the logic to process the incident here.
        // For example, log the incident, store it in a database, etc.
        Console.WriteLine($"Processing incident with raw data: {rawData}");
    }
}
