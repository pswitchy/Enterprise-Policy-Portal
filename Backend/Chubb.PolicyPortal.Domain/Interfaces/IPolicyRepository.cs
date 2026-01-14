using System.Collections.Generic;
using System.Threading.Tasks;
using Chubb.PolicyPortal.Domain.Entities;

namespace Chubb.PolicyPortal.Domain.Interfaces;

public interface IPolicyRepository : IRepository<Policy>
{
    Task<IEnumerable<Policy>> GetPoliciesWithHolderAsync();
    Task<Policy?> GetPolicyWithHolderAsync(int id);
}
