//--------------------------------------------------------------------------
// File:    PerformanceDiagnostics.cs
// Content:	Implementation of record PerformanceDiagnostics
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Performance diagnostic information for a Unit of Work.
/// </summary>
/// <param name="QueryCount">The number of database queries executed</param>
/// <param name="TotalQueryTime">The total time spent executing database queries</param>
/// <param name="SaveChangesCallCount">The number of SaveChanges calls</param>
/// <param name="TotalSaveChangesTime">The total time spent in SaveChanges operations</param>
/// <param name="PeakMemoryUsage">The peak memory usage of tracked entities</param>
public sealed record PerformanceDiagnostics(
    int QueryCount,
    TimeSpan TotalQueryTime,
    int SaveChangesCallCount,
    TimeSpan TotalSaveChangesTime,
    long PeakMemoryUsage)
{
    /// <summary>
    /// Gets the average query execution time
    /// </summary>
    public TimeSpan AverageQueryTime => QueryCount > 0 ?
        TimeSpan.FromTicks(TotalQueryTime.Ticks / QueryCount) :
        TimeSpan.Zero;

    /// <summary>
    /// Gets the average SaveChanges execution time
    /// </summary>
    public TimeSpan AverageSaveChangesTime => SaveChangesCallCount > 0 ?
        TimeSpan.FromTicks(TotalSaveChangesTime.Ticks / SaveChangesCallCount) :
        TimeSpan.Zero;

    /// <summary>
    /// Gets the total time spent on database operations
    /// </summary>
    public TimeSpan TotalDatabaseTime => TotalQueryTime + TotalSaveChangesTime;

    /// <summary>
    /// Gets whether the performance indicates potential issues
    /// </summary>
    public bool HasPerformanceIssues =>
        QueryCount > 100 ||
        TotalDatabaseTime.TotalSeconds > 10 ||
        PeakMemoryUsage > 100 * 1024 * 1024; // 100MB

    /// <summary>
    /// Gets the peak memory usage in a human-readable format
    /// </summary>
    public string PeakMemoryFormatted => PeakMemoryUsage switch
    {
        < 1024 => $"{PeakMemoryUsage} B",
        < 1024 * 1024 => $"{PeakMemoryUsage / 1024.0:F1} KB",
        < 1024 * 1024 * 1024 => $"{PeakMemoryUsage / (1024.0 * 1024):F1} MB",
        _ => $"{PeakMemoryUsage / (1024.0 * 1024 * 1024):F1} GB"
    };

    /// <summary>
    /// Creates an empty performance diagnostics record
    /// </summary>
    public static PerformanceDiagnostics Empty => new(
        QueryCount: 0,
        TotalQueryTime: TimeSpan.Zero,
        SaveChangesCallCount: 0,
        TotalSaveChangesTime: TimeSpan.Zero,
        PeakMemoryUsage: 0);

    /// <summary>
    /// Creates a performance diagnostics record with updated query metrics
    /// </summary>
    public PerformanceDiagnostics WithQuery(TimeSpan queryTime) => this with
    {
        QueryCount = QueryCount + 1,
        TotalQueryTime = TotalQueryTime + queryTime
    };

    /// <summary>
    /// Creates a performance diagnostics record with updated SaveChanges metrics
    /// </summary>
    public PerformanceDiagnostics WithSaveChanges(TimeSpan saveChangesTime) => this with
    {
        SaveChangesCallCount = SaveChangesCallCount + 1,
        TotalSaveChangesTime = TotalSaveChangesTime + saveChangesTime
    };

    /// <summary>
    /// Creates a performance diagnostics record with updated memory usage
    /// </summary>
    public PerformanceDiagnostics WithMemoryUsage(long memoryUsage) => this with
    {
        PeakMemoryUsage = Math.Max(PeakMemoryUsage, memoryUsage)
    };
}
