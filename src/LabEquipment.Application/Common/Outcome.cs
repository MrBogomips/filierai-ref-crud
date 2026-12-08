namespace LabEquipment.Application.Common;

/// <summary>The result of a change: success, or the failure that refused it.</summary>
public sealed record Outcome
{
    private Outcome(Failure? failure) => Failure = failure;

    public static Outcome Success { get; } = new((Failure?)null);

    public Failure? Failure { get; }

    public bool Succeeded => Failure is null;

    public static Outcome Fail(Failure failure) => new(failure);
}

/// <summary>The result of a change that yields a value on success.</summary>
public sealed record Outcome<T>
{
    private Outcome(T? value, Failure? failure) => (Value, Failure) = (value, failure);

    public T? Value { get; }

    public Failure? Failure { get; }

    public bool Succeeded => Failure is null;

    public static Outcome<T> Ok(T value) => new(value, null);

    public static Outcome<T> Fail(Failure failure) => new(default, failure);
}
