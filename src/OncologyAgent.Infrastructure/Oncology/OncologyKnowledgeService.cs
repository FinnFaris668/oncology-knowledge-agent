using System.Collections.Concurrent;
using OncologyAgent.Application.Abstractions;
using OncologyAgent.Domain.Entities;

namespace OncologyAgent.Infrastructure.Oncology;

public sealed class OncologyKnowledgeService
{
    private readonly IAzureAiClient _ai;
    private readonly IWorkdayClient _workday;
    private readonly ConcurrentDictionary<string, List<(string Role, string Content, IReadOnlyList<string> Citations)>> _chats = new();

    private static readonly IReadOnlyList<PatientCase> Cases =
    [
        new() { PatientId = "P-1001", DisplayName = "Jordan Lee", Age = 54, RiskBand = "Elevated", Factors = ["Family history", "Smoking history", "Age > 50"] },
        new() { PatientId = "P-1002", DisplayName = "Casey Nguyen", Age = 41, RiskBand = "Moderate", Factors = ["Occupational exposure"] },
        new() { PatientId = "P-1003", DisplayName = "Riley Brooks", Age = 36, RiskBand = "Low", Factors = ["Average population risk"] }
    ];

    public OncologyKnowledgeService(IAzureAiClient ai, IWorkdayClient workday)
    {
        _ai = ai; _workday = workday;
    }

    public IReadOnlyList<PatientCase> ListPatients() => Cases;
    public PatientCase? GetPatient(string id) => Cases.FirstOrDefault(c => c.PatientId.Equals(id, StringComparison.OrdinalIgnoreCase));

    public async Task<object> AssessAsync(string patientId, CancellationToken ct = default)
    {
        var patient = GetPatient(patientId) ?? throw new InvalidOperationException("Patient not found.");
        var completion = await _ai.CompleteAsync(
            "oncology risk counselor",
            $"Assess NG12 risk for {patient.DisplayName}, age {patient.Age}, factors: {string.Join(", ", patient.Factors)}",
            ct);
        return new
        {
            patient.PatientId,
            patient.DisplayName,
            patient.Age,
            patient.RiskBand,
            patient.Factors,
            narrative = completion.Text,
            citations = completion.Citations,
            provider = completion.Provider
        };
    }

    public async Task<object> ChatAsync(string sessionId, string message, CancellationToken ct = default)
    {
        var history = _chats.GetOrAdd(sessionId, _ => []);
        history.Add(("user", message, Array.Empty<string>()));
        var completion = await _ai.CompleteAsync("oncology knowledge base assistant", message, ct);
        history.Add(("assistant", completion.Text, completion.Citations));
        return new { sessionId, answer = completion.Text, citations = completion.Citations, provider = completion.Provider, turns = history };
    }

    public async Task<object> CliniciansAsync(string? q, CancellationToken ct = default)
    {
        var workers = await _workday.SearchWorkersAsync(q ?? "Oncology", ct);
        return workers.Where(w => w.Department.Contains("Oncology", StringComparison.OrdinalIgnoreCase) || w.Title.Contains("Nurse", StringComparison.OrdinalIgnoreCase) || (q?.Length > 0)).ToList();
    }
}
