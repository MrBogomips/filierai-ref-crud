namespace LabEquipment.Api.Tests.Support;

/// <summary>Unique values, so tests sharing a database never collide on unique columns.</summary>
internal static class Unique
{
    public static string Name(string prefix) => $"{prefix}-{Guid.NewGuid():N}";
}
