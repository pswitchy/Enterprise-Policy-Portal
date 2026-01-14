using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Chubb.PolicyPortal.Application.DTOs;
using Chubb.PolicyPortal.Application.Interfaces;

namespace Chubb.PolicyPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoliciesController : ControllerBase
{
    private readonly IPolicyService _policyService;

    public PoliciesController(IPolicyService policyService)
    {
        _policyService = policyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PolicyDto>>> GetAll()
    {
        var policies = await _policyService.GetAllPoliciesAsync();
        return Ok(policies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PolicyDto>> GetById(int id)
    {
        var policy = await _policyService.GetPolicyByIdAsync(id);
        if (policy == null)
        {
            return NotFound();
        }
        return Ok(policy);
    }

    [HttpPost]
    public async Task<ActionResult<PolicyDto>> Create(CreatePolicyDto createPolicyDto)
    {
        var policy = await _policyService.CreatePolicyAsync(createPolicyDto);
        return CreatedAtAction(nameof(GetById), new { id = policy.Id }, policy);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePolicyDto updatePolicyDto)
    {
        try
        {
            await _policyService.UpdatePolicyAsync(id, updatePolicyDto);
            return NoContent();
        }
        catch (System.Exception ex)
        {
            // Ideally handle custom exceptions (NotFoundException) separately
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _policyService.DeletePolicyAsync(id);
        return NoContent();
    }
}
