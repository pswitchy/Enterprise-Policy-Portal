using System.Collections.Generic;
using System.Threading.Tasks;
using Chubb.PolicyPortal.Application.DTOs;

namespace Chubb.PolicyPortal.Application.Interfaces;

public interface IPolicyService
{
    Task<IEnumerable<PolicyDto>> GetAllPoliciesAsync();
    Task<PolicyDto?> GetPolicyByIdAsync(int id);
    Task<PolicyDto> CreatePolicyAsync(CreatePolicyDto createPolicyDto);
    Task UpdatePolicyAsync(int id, UpdatePolicyDto updatePolicyDto);
    Task DeletePolicyAsync(int id);
}
