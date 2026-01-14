using System;
using System.ComponentModel.DataAnnotations;
using Chubb.PolicyPortal.Domain.Enums;

namespace Chubb.PolicyPortal.Application.DTOs;

public class UpdatePolicyDto
{
    [Required]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required]
    public PolicyType Type { get; set; }

    [Required]
    public decimal PremiumAmount { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public PolicyStatus Status { get; set; }
    
    [Required]
    public int PolicyHolderId { get; set; }
}
