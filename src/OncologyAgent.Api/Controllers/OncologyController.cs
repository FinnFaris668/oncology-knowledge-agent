using Microsoft.AspNetCore.Mvc;
using OncologyAgent.Infrastructure.Oncology;

namespace OncologyAgent.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class OncologyController : ControllerBase
{
    private readonly OncologyKnowledgeService _svc;
    public OncologyController(OncologyKnowledgeService svc) => _svc = svc;

    [HttpGet("patients")] public IActionResult Patients() => Ok(_svc.ListPatients());
    [HttpPost("patients/{id}/assess")] public async Task<IActionResult> Assess(string id, CancellationToken ct) => Ok(await _svc.AssessAsync(id, ct));

    public sealed record ChatRequest(string SessionId, string Message);
    [HttpPost("chat")] public async Task<IActionResult> Chat([FromBody] ChatRequest req, CancellationToken ct) => Ok(await _svc.ChatAsync(req.SessionId, req.Message, ct));

    [HttpGet("clinicians")] public async Task<IActionResult> Clinicians([FromQuery] string? q, CancellationToken ct) => Ok(await _svc.CliniciansAsync(q, ct));
}
