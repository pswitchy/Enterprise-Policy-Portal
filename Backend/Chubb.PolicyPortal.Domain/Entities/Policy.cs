using System;
using Chubb.PolicyPortal.Domain.Enums;

namespace Chubb.PolicyPortal.Domain.Entities;

public class Policy
{
    public int Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty; // e.g. POL-12345
    public PolicyType Type { get; set; }
    public decimal PremiumAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public PolicyStatus Status { get; set; }

    public int PolicyHolderId { get; set; }
    public PolicyHolder? PolicyHolder { get; set; }

    // Business Logic / Calculated Property example
    public bool IsActive => Status == PolicyStatus.Active && DateTime.Now >= StartDate && DateTime.Now <= EndDate;
}
