using System;
using wiin.DTOs;
using wiin.Services.Interfaces;

namespace wiin.Services;

public class WorkflowService: IWorkflowService
{
    private readonly IIncidentService _incidentService;

    public WorkflowService(IIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    public async Task StartWorkflowAsync(StartIncidentWorkflowRequest incidentRequest)
    {
        // Here you can add additional workflow logic if needed.
        // For now, we simply delegate to the IncidentService.
        _incidentService.ProcessIncident(incidentRequest.RawData);
        await Task.CompletedTask;
    }
}
