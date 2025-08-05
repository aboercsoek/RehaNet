//--------------------------------------------------------------------------
// File:    UnitOfWorkDiagnostics.cs
// Content:	Implementation of record UnitOfWorkDiagnostics
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Diagnostic information about the current state of a Unit of Work.
/// Useful for monitoring, debugging, and performance analysis.
/// </summary>
/// <param name="AddedEntitiesCount">The number of entities that have been added</param>
/// <param name="ModifiedEntitiesCount">The number of entities that have been modified</param>
/// <param name="DeletedEntitiesCount">The number of entities that have been deleted</param>
/// <param name="TotalTrackedEntities">The total number of tracked entities</param>
/// <param name="PendingDomainEventsCount">The number of pending domain events</param>
/// <param name="TransactionInfo">Information about the current transaction, if any</param>
/// <param name="Performance">Performance metrics for this Unit of Work</param>
/// <param name="EntitiesByType">A breakdown of entities by type</param>
public sealed record UnitOfWorkDiagnostics(
    int AddedEntitiesCount,
    int ModifiedEntitiesCount,
    int DeletedEntitiesCount,
    int TotalTrackedEntities,
    int PendingDomainEventsCount,
    TransactionDiagnostics? TransactionInfo,
    PerformanceDiagnostics Performance,
    IReadOnlyDictionary<string, EntityTypeDiagnostics> EntitiesByType)
{
    /// <summary>
    /// Gets whether there are any pending changes in the Unit of Work
    /// </summary>
    public bool HasPendingChanges => AddedEntitiesCount + ModifiedEntitiesCount + DeletedEntitiesCount > 0;

    /// <summary>
    /// Gets the total number of entities with changes (added + modified + deleted)
    /// </summary>
    public int ChangedEntitiesCount => AddedEntitiesCount + ModifiedEntitiesCount + DeletedEntitiesCount;

    /// <summary>
    /// Gets a summary string of the current Unit of Work state
    /// </summary>
    public string Summary => $"Added: {AddedEntitiesCount}, Modified: {ModifiedEntitiesCount}, " +
                            $"Deleted: {DeletedEntitiesCount}, Events: {PendingDomainEventsCount}";

    /// <summary>
    /// Creates an empty diagnostics record
    /// </summary>
    public static UnitOfWorkDiagnostics Empty => new(
        AddedEntitiesCount: 0,
        ModifiedEntitiesCount: 0,
        DeletedEntitiesCount: 0,
        TotalTrackedEntities: 0,
        PendingDomainEventsCount: 0,
        TransactionInfo: null,
        Performance: PerformanceDiagnostics.Empty,
        EntitiesByType: new Dictionary<string, EntityTypeDiagnostics>());
}
