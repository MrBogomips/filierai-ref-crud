using LabEquipment.Api.Tests.Support;
using LabEquipment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LabEquipment.Api.Tests;

public sealed class MigrationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void The_migrations_match_the_model()
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LabDbContext>();

        Assert.False(
            context.Database.HasPendingModelChanges(),
            "The model has changed since the last migration: add one with 'dotnet ef migrations add'.");
    }
}
