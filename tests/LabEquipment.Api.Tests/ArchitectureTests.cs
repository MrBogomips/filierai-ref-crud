using System.Reflection;
using LabEquipment.Application.Sites;
using LabEquipment.Infrastructure.Persistence;

namespace LabEquipment.Api.Tests;

/// <summary>Dependencies between layers point inwards: Api to Infrastructure to Application, never back.</summary>
public sealed class ArchitectureTests
{
    private static readonly Assembly Application = typeof(SiteService).Assembly;
    private static readonly Assembly Infrastructure = typeof(LabDbContext).Assembly;
    private static readonly Assembly Api = typeof(Program).Assembly;

    private static IEnumerable<string> References(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty);

    [Fact]
    public void Application_depends_on_no_other_layer_nor_on_data_access_or_web_frameworks()
    {
        var forbidden = References(Application).Where(name =>
            name == Infrastructure.GetName().Name
            || name == Api.GetName().Name
            || name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)
            || name.StartsWith("Microsoft.Data", StringComparison.Ordinal)
            || name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));

        Assert.Empty(forbidden);
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_the_api_nor_on_web_frameworks()
    {
        var forbidden = References(Infrastructure).Where(name =>
            name == Api.GetName().Name || name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));

        Assert.Empty(forbidden);
    }

    [Fact]
    public void Api_reaches_the_data_only_through_the_services()
    {
        var forbidden = References(Api).Where(name =>
            name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal)
            || name.StartsWith("Microsoft.Data", StringComparison.Ordinal));

        Assert.Empty(forbidden);
    }
}
