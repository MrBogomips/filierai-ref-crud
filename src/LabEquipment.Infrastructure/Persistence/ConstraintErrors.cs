using LabEquipment.Application.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LabEquipment.Infrastructure.Persistence;

/// <summary>Translates constraint violations reported by the database into failures the application owns.</summary>
internal static class ConstraintErrors
{
    // SQLite result codes: https://www.sqlite.org/rescode.html
    private const int Constraint = 19;
    private const int PrimaryKey = 1555;
    private const int Unique = 2067;
    private const int ForeignKey = 787;

    /// <summary>
    /// Runs an insert or an update: a unique violation becomes <see cref="Failure.Duplicate"/>, a foreign key
    /// violation <see cref="Failure.MissingReference"/>, a row deleted before the update was saved
    /// <see cref="Failure.NotFound"/>; anything else propagates.
    /// </summary>
    public static async Task<Outcome> TranslateWrite(Func<Task> write)
    {
        try
        {
            await write();
            return Outcome.Success;
        }
        catch (Exception exception) when (SqliteError(exception)?.SqliteExtendedErrorCode is PrimaryKey or Unique)
        {
            return Outcome.Fail(Failure.Duplicate);
        }
        catch (Exception exception) when (SqliteError(exception)?.SqliteExtendedErrorCode is ForeignKey)
        {
            return Outcome.Fail(Failure.MissingReference);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Outcome.Fail(Failure.NotFound);
        }
    }

    /// <summary>
    /// Runs a delete: the only constraint a delete can break is a foreign key from a dependent row, so any
    /// constraint violation becomes <see cref="Failure.InUse"/>. SQLite reports it at the end of the statement,
    /// without the extended foreign key code.
    /// </summary>
    public static async Task<Outcome> TranslateDelete(Func<Task> delete)
    {
        try
        {
            await delete();
            return Outcome.Success;
        }
        catch (Exception exception) when (SqliteError(exception)?.SqliteErrorCode is Constraint)
        {
            return Outcome.Fail(Failure.InUse);
        }
    }

    private static SqliteException? SqliteError(Exception exception) => exception switch
    {
        SqliteException direct => direct,
        DbUpdateException { InnerException: SqliteException inner } => inner,
        _ => null,
    };
}
