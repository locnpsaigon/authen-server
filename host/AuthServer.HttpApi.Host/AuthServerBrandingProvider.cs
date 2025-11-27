using Microsoft.Extensions.Localization;
using AuthServer.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace AuthServer;

[Dependency(ReplaceServices = true)]
public class AuthServerBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AuthServerResource> _localizer;

    public AuthServerBrandingProvider(IStringLocalizer<AuthServerResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
