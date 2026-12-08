namespace LabEquipment.Application.Common;

/// <summary>Why a request on the register failed.</summary>
public enum Failure
{
    /// <summary>The record does not exist.</summary>
    NotFound,

    /// <summary>A value that must be unique is already used by another record.</summary>
    Duplicate,

    /// <summary>The record refers to another record that does not exist.</summary>
    MissingReference,

    /// <summary>Other records still refer to the record to delete.</summary>
    InUse,
}
