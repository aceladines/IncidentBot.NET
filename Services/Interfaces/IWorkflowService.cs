using System;
using wiin.DTOs;

namespace wiin.Services.Interfaces;

public interface IWorkflowService
{
    Task StartWorkflowAsync(StartIncidentWorkflowRequest incidentRequest);
}
