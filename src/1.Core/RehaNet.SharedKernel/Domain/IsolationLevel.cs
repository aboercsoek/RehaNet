//--------------------------------------------------------------------------
// File:    IsolationLevel.cs
// Content:	Definition of enumeration IsolationLevel
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Specifies the isolation level for database transactions.
/// Defines how transaction isolation is handled and what phenomena are prevented.
/// </summary>
/// <remarks>
/// Isolation levels control the degree to which transactions are isolated from each other.
/// Higher isolation levels provide more consistency but may reduce concurrency and performance.
/// Lower isolation levels allow better performance but may introduce consistency issues.
/// 
/// The choice of isolation level depends on your application's requirements:
/// - Use ReadUncommitted for maximum performance when dirty reads are acceptable
/// - Use ReadCommitted for most general-purpose scenarios (default for most databases)
/// - Use RepeatableRead when you need consistent reads within a transaction
/// - Use Serializable for maximum consistency when phantom reads must be prevented
/// - Use Snapshot for optimistic concurrency with versioning support
/// 
/// In RehaNet context:
/// - User operations: ReadCommitted (balance of consistency and performance)
/// - Reports: ReadUncommitted (performance over consistency for read-only operations)
/// - Financial operations: Serializable (maximum consistency required)
/// - Bulk operations: ReadCommitted (good balance for large datasets)
/// </remarks>
public enum IsolationLevel
{
    /// <summary>
    /// No isolation level is specified. The isolation level is determined by the database provider.
    /// This should be used carefully as behavior may vary between different database systems.
    /// </summary>
    /// <remarks>
    /// Unspecified isolation level behavior:
    /// - SQL Server: Usually defaults to ReadCommitted
    /// - PostgreSQL: Usually defaults to ReadCommitted  
    /// - MySQL: Usually defaults to RepeatableRead
    /// - SQLite: Depends on journal mode
    /// 
    /// It's generally better to explicitly specify the isolation level for predictable behavior.
    /// </remarks>
    Unspecified = 0,

    /// <summary>
    /// No isolation level is enforced. Transactions can read uncommitted data from other transactions.
    /// This provides the highest concurrency but the lowest data consistency.
    /// </summary>
    /// <remarks>
    /// ReadUncommitted allows:
    /// - Dirty reads: Reading uncommitted changes from other transactions
    /// - Non-repeatable reads: Different results when reading the same data twice
    /// - Phantom reads: New rows appearing in subsequent reads
    /// 
    /// Use cases in RehaNet:
    /// - Read-only reporting where approximate data is acceptable
    /// - Performance-critical scenarios where consistency can be sacrificed
    /// - Bulk data exports where speed is more important than precision
    /// 
    /// ⚠️ Warning: Use with extreme caution in business-critical operations
    /// </remarks>
    ReadUncommitted = 1,

    /// <summary>
    /// Prevents dirty reads but allows non-repeatable reads and phantom reads.
    /// This is the default isolation level for most database systems and provides
    /// a good balance between consistency and performance.
    /// </summary>
    /// <remarks>
    /// ReadCommitted prevents:
    /// - Dirty reads: Cannot read uncommitted changes from other transactions
    /// 
    /// ReadCommitted allows:
    /// - Non-repeatable reads: The same query may return different results within the same transaction
    /// - Phantom reads: New rows may appear in subsequent range queries
    /// 
    /// Use cases in RehaNet:
    /// - Standard CRUD operations for users, documents, etc.
    /// - Most business operations where moderate consistency is sufficient
    /// - Web application scenarios where transactions are typically short-lived
    /// - Default choice for most RehaNet operations
    /// 
    /// ✅ Recommended for most RehaNet operations
    /// </remarks>
    ReadCommitted = 2,

    /// <summary>
    /// Prevents dirty reads and non-repeatable reads but allows phantom reads.
    /// Ensures that if a transaction reads a row, subsequent reads of that same row
    /// within the transaction will return the same value.
    /// </summary>
    /// <remarks>
    /// RepeatableRead prevents:
    /// - Dirty reads: Cannot read uncommitted changes
    /// - Non-repeatable reads: The same row will have consistent values throughout the transaction
    /// 
    /// RepeatableRead allows:
    /// - Phantom reads: New rows may still appear in range queries
    /// 
    /// Use cases in RehaNet:
    /// - Operations that need consistent row-level reads
    /// - Multi-step processes that read the same entities multiple times
    /// - Scenarios where data consistency within a transaction is critical
    /// - User profile updates where consistency across reads is important
    /// 
    /// Trade-off: Better consistency but potentially more lock contention
    /// </remarks>
    RepeatableRead = 3,

    /// <summary>
    /// Provides the highest isolation level by preventing dirty reads, non-repeatable reads,
    /// and phantom reads. Transactions are completely isolated from each other.
    /// </summary>
    /// <remarks>
    /// Serializable prevents:
    /// - Dirty reads: Cannot read uncommitted changes
    /// - Non-repeatable reads: Same rows have consistent values
    /// - Phantom reads: Range queries return consistent results
    /// 
    /// Use cases in RehaNet:
    /// - Financial operations or billing calculations
    /// - Critical business operations requiring absolute consistency
    /// - Operations involving complex business rules with multiple entities
    /// - Compliance-critical operations where data integrity is paramount
    /// 
    /// ⚠️ Warning: Highest consistency but lowest concurrency and performance
    /// May cause more deadlocks and lock timeouts
    /// </remarks>
    Serializable = 4,

    /// <summary>
    /// Uses row versioning to provide statement-level read consistency.
    /// Readers don't block writers and writers don't block readers.
    /// This isolation level is only supported by certain database systems (e.g., SQL Server).
    /// </summary>
    /// <remarks>
    /// Snapshot isolation characteristics:
    /// - Uses optimistic concurrency control
    /// - Prevents dirty reads, non-repeatable reads, and phantom reads
    /// - No reader/writer blocking (better concurrency than Serializable)
    /// - May throw update conflicts that need to be handled
    /// 
    /// Use cases in RehaNet:
    /// - High-concurrency scenarios where blocking must be minimized
    /// - Read-heavy operations that need consistency
    /// - Operations where optimistic concurrency is preferred
    /// - Long-running read operations that shouldn't block writes
    /// 
    /// Database support:
    /// ✅ SQL Server (with snapshot isolation enabled)
    /// ✅ PostgreSQL (as Repeatable Read with some differences)
    /// ❌ MySQL (not directly supported)
    /// ❌ SQLite (not supported)
    /// 
    /// Note: Requires database-level configuration in SQL Server
    /// </remarks>
    Snapshot = 5,

    /// <summary>
    /// A variant of snapshot isolation that provides additional guarantees.
    /// Only supported by certain database systems and may have different semantics.
    /// </summary>
    /// <remarks>
    /// Chaos isolation level is rarely used and its behavior depends on the database provider.
    /// It's generally not recommended for production applications.
    /// 
    /// This isolation level exists primarily for completeness with the .NET IsolationLevel enum
    /// but should be avoided in most RehaNet scenarios.
    /// 
    /// ⚠️ Not recommended for production use in RehaNet
    /// </remarks>
    Chaos = 6
}
