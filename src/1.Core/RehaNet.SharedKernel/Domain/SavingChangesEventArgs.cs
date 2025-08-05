//--------------------------------------------------------------------------
// File:    SavingChangesEventArgs.cs
// Content:	Implementation of class SavingChangesEventArgs
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------


namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Event arguments for the SavingChanges event.
/// </summary>
public class SavingChangesEventArgs : EventArgs
{
    /// <summary>
    /// Gets the entities that are about to be saved.
    /// </summary>
    public IReadOnlyCollection<object> Entities { get; init; } = Array.Empty<object>();

    /// <summary>
    /// Gets the domain events that will be dispatched after saving.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents { get; init; } = Array.Empty<IDomainEvent>();

    /// <summary>
    /// Gets or sets whether the save operation should be cancelled.
    /// Set this to true to prevent the changes from being saved.
    /// </summary>
    public bool Cancel { get; set; }

    /// <summary>
    /// Gets or sets additional context information for the save operation.
    /// </summary>
    public Dictionary<string, object> Context { get; init; } = new();
}
