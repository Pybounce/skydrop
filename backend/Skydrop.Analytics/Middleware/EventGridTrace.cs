using System.Diagnostics;
using Azure.Messaging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;

public class EventGridTrace : IFunctionsWorkerMiddleware
{
    private static readonly ActivitySource Source = new("Skydrop.Analytics");

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        var logger = context.GetLogger<EventGridTrace>();

        var bindingTypes = string.Join(",", context.FunctionDefinition.InputBindings.Values.Select(b => b.Type));
        var trigger = context.FunctionDefinition.InputBindings.Values
            .FirstOrDefault(b => b.Type.Equals("eventGridTrigger", StringComparison.OrdinalIgnoreCase));

        if (trigger is null)
        {
            logger.LogWarning("EGTRACE no eventGridTrigger found. Bindings: {Bindings}", bindingTypes);
            await next(context);
            return;
        }

        string? tp = null, ts = null;
        try
        {
            var input = await context.BindInputAsync<CloudEvent>(trigger);
            var attrs = input.Value?.ExtensionAttributes;
            tp = attrs?.TryGetValue("traceparent", out var a) == true ? a?.ToString() : null;
            ts = attrs?.TryGetValue("tracestate", out var b) == true ? b?.ToString() : null;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "EGTRACE failed to read CloudEvent");
        }

        var parsed = ActivityContext.TryParse(tp, ts, isRemote: true, out var parent);
        using var activity = Source.StartActivity(context.FunctionDefinition.Name, ActivityKind.Consumer, parent);

        logger.LogWarning(
            "EGTRACE fn={Fn} traceparent={Tp} parsed={Parsed} activity={Activity} current={Current}",
            context.FunctionDefinition.Name, tp ?? "null", parsed,
            activity?.Id ?? "null", Activity.Current?.Id ?? "null");

        await next(context);
    }
}