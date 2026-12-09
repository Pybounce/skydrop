using System.Diagnostics;
using Azure.Messaging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;

public class EventGridTrace : IFunctionsWorkerMiddleware
{
    private static readonly ActivitySource Source = new("Skydrop.Analytics");

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        var trigger = context.FunctionDefinition.InputBindings.Values
            .FirstOrDefault(b => b.Type.Equals("eventGridTrigger", StringComparison.OrdinalIgnoreCase));

        if (trigger is null) { await next(context); return; }

        var input = await context.BindInputAsync<CloudEvent>(trigger);
        var attrs = input.Value?.ExtensionAttributes;

        ActivityContext.TryParse(
            attrs?.TryGetValue("traceparent", out var tp) == true ? tp?.ToString() : null,
            attrs?.TryGetValue("tracestate", out var ts) == true ? ts?.ToString() : null,
            isRemote: true,
            out var parent);

        using var activity = Source.StartActivity(context.FunctionDefinition.Name, ActivityKind.Consumer, parent);
        await next(context);
    }
}