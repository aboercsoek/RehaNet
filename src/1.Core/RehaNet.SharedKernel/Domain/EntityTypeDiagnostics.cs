//--------------------------------------------------------------------------
// File:    EntityTypeDiagnostics.cs
// Content:	Implementation of record EntityTypeDiagnostics
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Diagnostic information about entities of a specific type.
/// </summary>
/// <param name="TypeName">The type name of the entities</param>
/// <param name="AddedCount">The number of added entities of this type</param>
/// <param name="ModifiedCount">The number of modified entities of this type</param>
/// <param name="DeletedCount">The number of deleted entities of this type</param>
/// <param name="UnchangedCount">The number of unchanged entities of this type</param>
public sealed record EntityTypeDiagnostics(
    string TypeName,
    int AddedCount,
    int ModifiedCount,
    int DeletedCount,
    int UnchangedCount)
{
    /// <summary>
    /// Gets the total number of entities of this type
    /// </summary>
    public int TotalCount => AddedCount + ModifiedCount + DeletedCount + UnchangedCount;

    /// <summary>
    /// Gets the number of entities with changes (added + modified + deleted)
    /// </summary>
    public int ChangedCount => AddedCount + ModifiedCount + DeletedCount;

    /// <summary>
    /// Gets whether this entity type has any changes
    /// </summary>
    public bool HasChanges => ChangedCount > 0;

    /// <summary>
    /// Gets a summary of changes for this entity type
    /// </summary>
    public string ChangesSummary => HasChanges ?
        $"{TypeName}: +{AddedCount} ~{ModifiedCount} -{DeletedCount}" :
        $"{TypeName}: no changes";

    /// <summary>
    /// Creates an empty entity type diagnostics record
    /// </summary>
    public static EntityTypeDiagnostics Empty(string typeName) => new(
        TypeName: typeName,
        AddedCount: 0,
        ModifiedCount: 0,
        DeletedCount: 0,
        UnchangedCount: 0);

    /// <summary>
    /// Creates an entity type diagnostics record with an added entity
    /// </summary>
    public EntityTypeDiagnostics WithAdded() => this with { AddedCount = AddedCount + 1 };

    /// <summary>
    /// Creates an entity type diagnostics record with a modified entity
    /// </summary>
    public EntityTypeDiagnostics WithModified() => this with { ModifiedCount = ModifiedCount + 1 };

    /// <summary>
    /// Creates an entity type diagnostics record with a deleted entity
    /// </summary>
    public EntityTypeDiagnostics WithDeleted() => this with { DeletedCount = DeletedCount + 1 };

    /// <summary>
    /// Creates an entity type diagnostics record with an unchanged entity
    /// </summary>
    public EntityTypeDiagnostics WithUnchanged() => this with { UnchangedCount = UnchangedCount + 1 };
}


