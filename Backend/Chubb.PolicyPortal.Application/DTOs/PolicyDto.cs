using System;
using Chubb.PolicyPortal.Domain.Enums;

namespace Chubb.PolicyPortal.Application.DTOs;

public class PolicyDto
{
    public int Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public PolicyType Type { get; set; }
    public decimal PremiumAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public PolicyStatus Status { get; set; }
    public int PolicyHolderId { get; set; }
    public string PolicyHolderName { get; set; } = string.Empty; // Flattened property
}
