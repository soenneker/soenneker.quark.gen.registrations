using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.Bradix;
using TUnit.Core;

namespace Soenneker.Quark.Gen.Registrations.Tests;

public sealed class QuarkRegistrationsTests
{
    [Test]
    public void Includes_Quark_and_transitive_Bradix_services()
    {
        var services = new ServiceCollection();
        var options = new QuarkOptions();
        services.AddQuarkOptionsAsScoped(options);
        services.AddGeneratedQuarkAsScoped();
        _ = typeof(ISonnerService);

        foreach (string name in new[] { "ICarouselInterop", "ISelectInterop", "ISonnerService", "ISonnerInterop", "ICodeEditorInterop", "IClipboardUtil" })
            if (services.Count(item => item.ServiceType.Name == name) != 1)
                throw new InvalidOperationException(name);

        if (services.Any(item => item.ServiceType.Name is "ICalendarInterop" or "IBradixSuiteInterop"))
            throw new InvalidOperationException("Unrelated features were registered.");
        if (services.Single(item => item.ServiceType == typeof(QuarkOptions)).ImplementationInstance != options)
            throw new InvalidOperationException("Options were replaced.");
    }

    [Test]
    public void Preserves_custom_portal()
    {
        var services = new ServiceCollection();
        services.AddScoped<IPortalInterop>(_ => throw new NotSupportedException());
        services.AddGeneratedQuarkAsScoped();
        if (services.Single(item => item.ServiceType == typeof(IPortalInterop)).ImplementationFactory == null)
            throw new InvalidOperationException("Custom portal was replaced.");
    }

    [Test]
    public void Uses_Quark_portal_for_Bradix_portals()
    {
        var services = new ServiceCollection();
        services.AddScoped<IPortalInterop, PortalInterop>();
        services.AddGeneratedQuarkAsScoped();
        if (services.Single(item => item.ServiceType == typeof(IPortalInterop)).ImplementationType != typeof(QuarkPortalInterop))
            throw new InvalidOperationException("Incorrect portal implementation.");
    }
}
