using OncologyAgent.Application.Abstractions;
using OncologyAgent.Infrastructure.AzureAi;
using OncologyAgent.Infrastructure.Options;
using OncologyAgent.Infrastructure.Payments;
using OncologyAgent.Infrastructure.Workday;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace OncologyAgent.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<WorkdayOptions>(configuration.GetSection(WorkdayOptions.SectionName));
        services.Configure<AzureAiOptions>(configuration.GetSection(AzureAiOptions.SectionName));
        services.Configure<PaymentsOptions>(configuration.GetSection(PaymentsOptions.SectionName));

        services.AddSingleton<IWorkdayClient, MockWorkdayClient>();
        services.AddSingleton<IAzureAiClient, LocalAzureAiClient>();
        services.AddSingleton<IPaymentGateway>(sp =>
                {
                    var opts = configuration.GetSection(PaymentsOptions.SectionName).Get<PaymentsOptions>() ?? new PaymentsOptions();
                    if (string.Equals(opts.Mode, "StripeTest", StringComparison.OrdinalIgnoreCase))
                    {
                        return new StripeTestPaymentGateway(Microsoft.Extensions.Options.Options.Create(opts));
                    }
                    return new MockPaymentGateway();
                });

services.AddSingleton<OncologyAgent.Infrastructure.Oncology.OncologyKnowledgeService>();
        return services;
    }
}
