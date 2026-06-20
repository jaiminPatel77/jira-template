using TaskFlow.Api.Middleware;

namespace TaskFlow.Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication ConfigureTaskFlowPipeline(this WebApplication app)
    {
        app.UseMiddleware<ExceptionMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseCors(CorsExtensions.FrontendPolicyName);
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }
}
