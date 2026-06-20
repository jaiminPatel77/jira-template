namespace TaskFlow.Api.Extensions;

public static class CorsExtensions
{
    public const string FrontendPolicyName = "Frontend";

    public static IServiceCollection AddFrontendCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(FrontendPolicyName, policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                    .WithHeaders("Authorization", "Content-Type")
                    .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS");
            });
        });

        return services;
    }
}
