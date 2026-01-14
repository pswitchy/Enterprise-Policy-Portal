using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Chubb.PolicyPortal.Domain.Entities;
using Chubb.PolicyPortal.Domain.Interfaces;
using Chubb.PolicyPortal.Infrastructure.Data;

namespace Chubb.PolicyPortal.Infrastructure.Repositories;

public class PolicyRepository : Repository<Policy>, IPolicyRepository
{
    public PolicyRepository(PolicyDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Policy>> GetPoliciesWithHolderAsync()
    {
        return await _context.Policies
            .Include(p => p.PolicyHolder)
            .ToListAsync();
    }

    public async Task<Policy?> GetPolicyWithHolderAsync(int id)
    {
        return await _context.Policies
            .Include(p => p.PolicyHolder)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
