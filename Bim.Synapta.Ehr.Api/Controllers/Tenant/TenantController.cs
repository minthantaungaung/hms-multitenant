using Bim.Synapta.Ehr.Application.Features.TenantService.Commands;
using Bim.Synapta.Ehr.Application.Features.TenantService.Queries;
using Bim.Synapta.Ehr.Contracts.DTOs.Tenants;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bim.Synapta.Ehr.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TenantController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("provision")]
        public async Task<IActionResult> ProvisionTenants(CancellationToken ct)
        {
            var result = await _mediator.Send(new ProvisionTenantsCommand(), ct);
            return Ok(new { message = "Tenant provisioning triggered.", success = result });
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTenant([FromBody] CreateTenantDto request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Tenant name is required");

            var tenantId = await _mediator.Send(new CreateTenantCommand(
                request.Name,
                request.OrgName,
                request.OrgGroupName
            ), ct);

            // Optionally fetch the created tenant to return full details
            var tenant = await _mediator.Send(new GetTenantByIdQuery(tenantId), ct);

            if (tenant == null)
                return NotFound();

            return Ok(new
            {
                tenant.TenantId,
                tenant.Name,
                tenant.DbName,
                tenant.TenantStatus,
                tenant.CreatedAt
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTenantById(Guid id, CancellationToken ct)
        {
            var tenant = await _mediator.Send(new GetTenantByIdQuery(id), ct);
            if (tenant == null)
                return NotFound();
            return Ok(tenant);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllTenants(CancellationToken ct)
        {
            var tenants = await _mediator.Send(new GetAllTenantsQuery(), ct);
            return Ok(tenants);
        }
    }
}
