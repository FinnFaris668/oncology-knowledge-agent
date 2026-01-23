namespace OncologyAgent.Domain.Entities;

public sealed class PatientCase
{
    public string PatientId { get; init; } = "";
    public string DisplayName { get; init; } = "";
    public int Age { get; init; }
    public string RiskBand { get; set; } = "Moderate";
    public List<string> Factors { get; init; } = [];
}
