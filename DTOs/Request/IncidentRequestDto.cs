using System;
using System.ComponentModel.DataAnnotations;

namespace wiin.DTOs;

public record StartIncidentWorkflowRequest()
{
    [Required()]
    [MinLength(50, ErrorMessage = "RawData must be at least 50 characters long.")]
    public required string RawData { get; init; }
};