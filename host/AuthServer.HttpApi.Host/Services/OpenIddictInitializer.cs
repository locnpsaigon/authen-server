using System.Threading;
using System.Threading.Tasks;
using AuthServer.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenIddict.Abstractions;
using Volo.Abp.Validation;

public class OpenIddictInitializer(IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var serviceScope = scopeFactory.CreateScope();

        // Ensure db created
        await EnsureDbCreatedAsync(serviceScope, cancellationToken);

        // Create scopes
        await CreateScopes(serviceScope, cancellationToken);

        // Create client apps
        await CreateApplications(serviceScope, cancellationToken, false);

    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
    }

    #region Private members
    private static async Task EnsureDbCreatedAsync(IServiceScope serviceScope, CancellationToken cancellationToken)
    {
        var dbContext = serviceScope.ServiceProvider.GetService<AuthServerDbContext>()
            ?? throw new AbpValidationException("Fail to get dbcontext instance!!!");
        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    private static async Task CreateApplications(
        IServiceScope serviceScope,
        CancellationToken cancellationToken,
        bool deletedExisted = false)
    {
        var service = serviceScope.ServiceProvider.GetService<IOpenIddictApplicationManager>()
            ?? throw new AbpValidationException("Fail to get openiddict app manager!!!");

        // Create resorce api client app
        var apiClientId = "api-client";
        var apiClientApp = await service.FindByClientIdAsync(apiClientId, cancellationToken);
        if (apiClientApp is not null && deletedExisted)
        {
            await service.DeleteAsync(apiClientApp);
        }
        if (apiClientApp is null)
        {
            var descriptor = new OpenIddictApplicationDescriptor
            {
                ClientId = apiClientId,
                ClientSecret = "Api@123",
                DisplayName = "Sample Resource API",
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "api"
                }
            };
            await service.CreateAsync(descriptor, cancellationToken);
        }

        // Create webui client app
        var webClientId = "web-client";
        var webClientApp = await service.FindByClientIdAsync(webClientId, cancellationToken);
        if (webClientApp is not null && deletedExisted)
        {
            await service.DeleteAsync(webClientApp);
        }
        if (webClientApp is null)
        {
            var descriptor = new OpenIddictApplicationDescriptor
            {
                ClientId = webClientId,
                ClientSecret = "Web@123",
                DisplayName = "Sample Web Application",
                Permissions =
                {
                    OpenIddictConstants.Permissions.ResponseTypes.Token,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.Endpoints.EndSession,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.Endpoints.PushedAuthorization,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Roles,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "openid",
                    OpenIddictConstants.Permissions.Prefixes.Scope + "my-resource-api",
                    OpenIddictConstants.Permissions.Prefixes.Scope + "web"
                }
            };
            await service.CreateAsync(descriptor, cancellationToken);
        }
    }

    private static async Task CreateScopes(IServiceScope serviceScope, CancellationToken cancellationToken)
    {
        var scopes = new string[]
        {
            OpenIddictConstants.Permissions.Scopes.Email,
            OpenIddictConstants.Permissions.Scopes.Profile,
            OpenIddictConstants.Permissions.Scopes.Roles,
            "web",
            "api"
        };
        var service = serviceScope.ServiceProvider.GetService<IOpenIddictScopeManager>()
            ?? throw new AbpValidationException("Fail to get scope openiddict scope manager!!!");
        foreach (var scope in scopes)
        {
            if (await service.FindByNameAsync(scope, cancellationToken) is null)
            {
                await service.CreateAsync(new OpenIddictScopeDescriptor
                {
                    Name = scope,
                    Description = $"Scope {scope}",
                    Resources = { scope }
                }
                , cancellationToken);
            }
        }
    }
    #endregion
}