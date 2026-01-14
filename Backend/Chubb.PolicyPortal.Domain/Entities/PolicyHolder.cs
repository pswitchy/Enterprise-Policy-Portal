using System;
using System.Collections.Generic;

namespace Chubb.PolicyPortal.Domain.Entities;

public class PolicyHolder
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty; // Unique?
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Policy> Policies { get; set; } = new List<Policy>();
}
