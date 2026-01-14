using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Chubb.PolicyPortal.Application.DTOs;
using Chubb.PolicyPortal.Application.Interfaces;
using Chubb.PolicyPortal.Domain.Entities;
using Chubb.PolicyPortal.Domain.Interfaces;

namespace Chubb.PolicyPortal.Application.Services;

public class PolicyService : IPolicyService
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public PolicyService(IPolicyRepository policyRepository, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PolicyDto>> GetAllPoliciesAsync()
    {
        var policies = await _policyRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<PolicyDto>>(policies);
    }

    public async Task<PolicyDto?> GetPolicyByIdAsync(int id)
    {
        var policy = await _policyRepository.GetByIdAsync(id);
        return _mapper.Map<PolicyDto>(policy);
    }

    public async Task<PolicyDto> CreatePolicyAsync(CreatePolicyDto createPolicyDto)
    {
        var policy = _mapper.Map<Policy>(createPolicyDto);
        
        await _policyRepository.AddAsync(policy);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<PolicyDto>(policy);
    }

    public async Task UpdatePolicyAsync(int id, UpdatePolicyDto updatePolicyDto)
    {
        var existingPolicy = await _policyRepository.GetByIdAsync(id);
        if (existingPolicy == null)
        {
            throw new System.Exception($"Policy with id {id} not found");
        }

        _mapper.Map(updatePolicyDto, existingPolicy);
        
        await _policyRepository.UpdateAsync(existingPolicy);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeletePolicyAsync(int id)
    {
        await _policyRepository.DeleteAsync(id);
        await _unitOfWork.CompleteAsync();
    }
}
