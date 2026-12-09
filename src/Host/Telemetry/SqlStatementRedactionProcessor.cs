using System.Diagnostics;
using OpenTelemetry;

namespace ApiHost.Telemetry;

/// <summary>
/// Drops SQL statement text from SqlClient spans. The instrumentation records it by default, and the telemetry
/// specification says no database statements are exported by default. Parameter values are already off.
/// </summary>
internal sealed class SqlStatementRedactionProcessor : BaseProcessor<Activity>
{
    internal const string SqlClientSourceName = "OpenTelemetry.Instrumentation.SqlClient";

    private static readonly string[] StatementTags = ["db.query.text", "db.statement"];

    public override void OnEnd(Activity activity)
    {
        if (activity.Source.Name != SqlClientSourceName)
            return;

        foreach (var tag in StatementTags)
            activity.SetTag(tag, null);
    }
}
