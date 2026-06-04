using Xunit;
using OncologyAgent.Infrastructure.AzureAi;
using OncologyAgent.Infrastructure.Oncology;
using OncologyAgent.Infrastructure.Workday;

namespace OncologyAgent.UnitTests;

public class OncologyTests
{
    [Fact]
    public async Task Assess_Returns_Narrative()
    {
        var svc = new OncologyKnowledgeService(new LocalAzureAiClient(), new MockWorkdayClient());
        var result = await svc.AssessAsync("P-1001");
        var json = System.Text.Json.JsonSerializer.Serialize(result);
        Assert.Contains("P-1001", json);
        Assert.Contains("narrative", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Chat_Returns_Answer()
    {
        var svc = new OncologyKnowledgeService(new LocalAzureAiClient(), new MockWorkdayClient());
        var result = await svc.ChatAsync("s1", "What NG12 risk factors matter?");
        var json = System.Text.Json.JsonSerializer.Serialize(result);
        Assert.Contains("answer", json, StringComparison.OrdinalIgnoreCase);
    }
}
