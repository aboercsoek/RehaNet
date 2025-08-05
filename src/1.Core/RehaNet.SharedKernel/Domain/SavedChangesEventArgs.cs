//--------------------------------------------------------------------------
// File:    SavedChangesEventArgs.cs
// Content:	Implementation of class SavedChangesEventArgs
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Event arguments for the SavedChanges event.
/// </summary>
public class SavedChangesEventArgs : EventArgs
{
    /// <summary>
    /// Gets the number of entities that were saved.
    /// </summary>
    public int SavedEntitiesCount { get; init; }

    /// <summary>
    /// Gets the entities that were saved.
    /// </summary>
    public IReadOnlyCollection<object> SavedEntities { get; init; } = Array.Empty<object>();

    /// <summary>
    /// Gets the domain events that are about to be dispatched.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents { get; init; } = Array.Empty<IDomainEvent>();

    /// <summary>
    /// Gets the time taken to save the changes.
    /// </summary>
    public TimeSpan SaveDuration { get; init; }

    /// <summary>
    /// Gets additional context information for the save operation.
    /// </summary>
    public Dictionary<string, object> Context { get; init; } = new();
}