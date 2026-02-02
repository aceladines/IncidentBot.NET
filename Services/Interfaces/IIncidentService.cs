using System;

namespace wiin.Services.Interfaces;

public interface IIncidentService
{
    void ProcessIncident(string rawData);
}
