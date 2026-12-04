using Microsoft.AspNetCore.Mvc.Controllers;

namespace YMes.Api.Security;

// Preserve the four existing edge protections when clients reach the API
// directly (for example through the home-PC Vite proxy).
public static class RestrictedWriteGuard
{
    private static readonly PathString[] ProtectedPaths =
    [
        new("/api/wip/equipment-consume-status"),
        new("/api/wip/lot-property-adjust"),
        new("/api/wip/hotlot-priority"),
        new("/api/qc/sampling-plans")
    ];

    private static readonly HashSet<string> ProtectedControllers = new(StringComparer.Ordinal)
    {
        "YMes.Api.Wip.Wp303EquipmentConsumeStatusController",
        "YMes.Api.Wip.Wp913LotPropertyAdjustController",
        "YMes.Api.Wip.Wp914HotLotPriorityController",
        "YMes.Api.Quality.Qc103Controller"
    };

    public static bool Blocks(HttpContext context)
    {
        if (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method))
            return false;

        // Route metadata protects action aliases; the segment-aware path check
        // also protects OPTIONS and 405 endpoints without an MVC action.
        var controller = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>()
            ?.ControllerTypeInfo.FullName;
        return (controller is not null && ProtectedControllers.Contains(controller)) ||
               ProtectedPaths.Any(prefix => context.Request.Path.StartsWithSegments(prefix));
    }
}
