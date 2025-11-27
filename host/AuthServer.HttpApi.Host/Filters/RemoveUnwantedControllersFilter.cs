using System;
using System.Linq;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AuthServer.Filters;

public class RemoveUnwantedControllersFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var unnecessary = new[]
        {
            "/api/identity",
            "/api/account",
            "/api/users",
            "/api/roles",
            "/api/setting-management",
            "/api/feature-management",
            "/api/permission-management",
            "/api/multi-tenancy",
        };

        var removeKeys = swaggerDoc.Paths
            .Where(p => unnecessary.Any(u => p.Key.StartsWith(u)))
            .Select(p => p.Key)
            .ToList();

        foreach (var key in removeKeys)
        {
            swaggerDoc.Paths.Remove(key);
        }
    }
}
