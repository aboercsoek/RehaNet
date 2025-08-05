//--------------------------------------------------------------------------
// File:    ValueObject.cs
// Content:	Implementation of class ValueObject
// Author:	Andreas Börcsök
// Copyright © 2025 Andreas Börcsök
// License: GNU General Public License v3.0
//--------------------------------------------------------------------------
using System.Reflection;

namespace RehaNet.SharedKernel.Domain;

/// <summary>
/// Base class for all value objects in the RehaNet system.
/// Implements the Value Object pattern from Domain-Driven Design (DDD).
/// Value objects are immutable objects that are defined by their attributes rather than identity.
/// </summary>
/// <remarks>
/// Value Objects have the following characteristics:
/// - Immutable: Once created, their state cannot be changed
/// - Equality by value: Two value objects are equal if all their attributes are equal
/// - No identity: They don't have a unique identifier like entities
/// - Side-effect free: Methods on value objects don't change their state
/// - Replaceable: When you need to change a value object, you create a new one
/// 
/// Examples of Value Objects in RehaNet:
/// - Email addresses
/// - Names (FirstName, LastName)
/// - Addresses
/// - Money amounts
/// - Date ranges
/// </remarks>
public abstract class ValueObject : IEquatable<ValueObject>
{
    /// <summary>
    /// Gets the components that define the equality of this value object.
    /// Derived classes must implement this method to return all properties
    /// that should be considered when comparing two instances for equality.
    /// </summary>
    /// <returns>An enumerable of objects representing the equality components</returns>
    /// <remarks>
    /// This method is the core of the Value Object pattern implementation.
    /// It should return all properties that define the value object's identity.
    /// The order of components matters for equality comparison.
    /// 
    /// Example implementation:
    /// <code>
    /// protected override IEnumerable&lt;object&gt; GetEqualityComponents()
    /// {
    ///     yield return Street;
    ///     yield return City;
    ///     yield return PostalCode;
    ///     yield return Country;
    /// }
    /// </code>
    /// </remarks>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    /// <summary>
    /// Determines whether the specified value object is equal to the current value object.
    /// Two value objects are considered equal if all their equality components are equal.
    /// </summary>
    /// <param name="other">The value object to compare with the current value object</param>
    /// <returns>True if the specified value object is equal to the current value object; otherwise, false</returns>
    /// <remarks>
    /// This method implements value-based equality comparison, which is the defining
    /// characteristic of value objects. Unlike entities, value objects don't have identity
    /// and are compared based on their attribute values.
    /// </remarks>
    public virtual bool Equals(ValueObject? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        // Value objects of different types are never equal
        if (GetType() != other.GetType())
            return false;

        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current value object
    /// </summary>
    /// <param name="obj">The object to compare with the current value object</param>
    /// <returns>True if the specified object is equal to the current value object; otherwise, false</returns>
    public override bool Equals(object? obj)
    {
        return obj is ValueObject valueObject && Equals(valueObject);
    }

    /// <summary>
    /// Returns a hash code for the current value object.
    /// The hash code is computed based on all equality components.
    /// </summary>
    /// <returns>A hash code for the current value object</returns>
    /// <remarks>
    /// This implementation ensures that value objects that are equal
    /// (according to the Equals method) have the same hash code.
    /// This is crucial for using value objects as keys in dictionaries
    /// or when storing them in hash-based collections.
    /// </remarks>
    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Where(component => component is not null)
            .Aggregate(0, (hashCode, component) =>
                HashCode.Combine(hashCode, component!.GetHashCode()));
    }

    /// <summary>
    /// Determines whether two value objects are equal
    /// </summary>
    /// <param name="left">The first value object to compare</param>
    /// <param name="right">The second value object to compare</param>
    /// <returns>True if the value objects are equal; otherwise, false</returns>
    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        return Equals(left, right);
    }

    /// <summary>
    /// Determines whether two value objects are not equal
    /// </summary>
    /// <param name="left">The first value object to compare</param>
    /// <param name="right">The second value object to compare</param>
    /// <returns>True if the value objects are not equal; otherwise, false</returns>
    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !Equals(left, right);
    }

    /// <summary>
    /// Returns a string representation of the value object.
    /// By default, this includes the type name and all equality components.
    /// </summary>
    /// <returns>A string representation of the value object</returns>
    /// <remarks>
    /// This method provides a meaningful string representation for debugging
    /// and logging purposes. Derived classes can override this method to provide
    /// more specific string representations if needed.
    /// </remarks>
    public override string ToString()
    {
        var components = GetEqualityComponents()
            .Where(component => component is not null)
            .Select(component => component!.ToString())
            .Where(str => !string.IsNullOrEmpty(str));

        return $"{GetType().Name} [{string.Join(", ", components)}]";
    }

    /// <summary>
    /// Creates a shallow copy of the current value object.
    /// Since value objects are immutable, this returns the same instance.
    /// </summary>
    /// <returns>The current value object instance</returns>
    /// <remarks>
    /// Value objects are immutable, so there's no need to create a new instance
    /// when copying. This method is provided for consistency with the .NET object model
    /// and can be useful in generic scenarios where copying behavior is expected.
    /// </remarks>
    public virtual ValueObject Copy()
    {
        return this; // Value objects are immutable, so we can return the same instance
    }

    /// <summary>
    /// Validates the value object's state according to business rules.
    /// </summary>
    /// <returns>A collection of validation error messages, empty if the value object is valid</returns>
    /// <remarks>
    /// This method should be overridden in derived classes to implement value object-specific
    /// validation logic. It's typically called during construction to ensure the value object
    /// is created in a valid state.
    /// 
    /// Since value objects are immutable, validation should occur at construction time
    /// and invalid value objects should not be allowed to exist.
    /// </remarks>
    public virtual IEnumerable<string> Validate()
    {
        // Base implementation - no validation errors
        // Derived classes should override this method to provide specific validation logic
        return Enumerable.Empty<string>();
    }

    /// <summary>
    /// Checks if the value object is in a valid state and throws an exception if not.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the value object is in an invalid state</exception>
    /// <remarks>
    /// This method is useful for ensuring value object invariants are maintained during construction.
    /// It should be called in constructors or factory methods to verify the value object's state.
    /// Since value objects should always be valid, this method throws an exception rather than
    /// returning validation results like entities might do.
    /// </remarks>
    public virtual void EnsureValidState()
    {
        var validationErrors = Validate().ToList();
        if (validationErrors.Any())
        {
            var errorMessage = string.Join("; ", validationErrors);
            throw new ArgumentException($"Value object {GetType().Name} is in an invalid state: {errorMessage}");
        }
    }

    /// <summary>
    /// Compares this value object with another value object of the same type using reflection.
    /// This method can be used as an alternative to implementing GetEqualityComponents manually.
    /// </summary>
    /// <param name="other">The other value object to compare with</param>
    /// <returns>True if all public properties are equal; otherwise, false</returns>
    /// <remarks>
    /// This method uses reflection to compare all public properties automatically.
    /// While convenient, it has performance implications and should be used carefully.
    /// It's recommended to implement GetEqualityComponents manually for better performance
    /// and explicit control over which properties participate in equality comparison.
    /// 
    /// This method is marked as protected to discourage direct use in favor of the
    /// standard Equals method that relies on GetEqualityComponents.
    /// </remarks>
    protected virtual bool EqualsUsingReflection(ValueObject? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        var properties = GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead)
            .OrderBy(p => p.Name); // Ensure consistent ordering

        foreach (var property in properties)
        {
            var thisValue = property.GetValue(this);
            var otherValue = property.GetValue(other);

            if (!Equals(thisValue, otherValue))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Gets a hash code using reflection on all public properties.
    /// This method can be used as an alternative to implementing GetEqualityComponents manually.
    /// </summary>
    /// <returns>A hash code computed from all public properties</returns>
    /// <remarks>
    /// This method uses reflection to compute hash codes from all public properties automatically.
    /// While convenient, it has performance implications and should be used carefully.
    /// It's recommended to implement GetEqualityComponents manually for better performance.
    /// 
    /// This method is marked as protected to discourage direct use in favor of the
    /// standard GetHashCode method that relies on GetEqualityComponents.
    /// </remarks>
    protected virtual int GetHashCodeUsingReflection()
    {
        var properties = GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead)
            .OrderBy(p => p.Name) // Ensure consistent ordering
            .Select(p => p.GetValue(this))
            .Where(value => value is not null);

        return properties.Aggregate(0, (hashCode, value) =>
            HashCode.Combine(hashCode, value!.GetHashCode()));
    }

    /// <summary>
    /// Creates a new instance of the value object with modified properties.
    /// This method uses reflection to create a copy with some properties changed.
    /// </summary>
    /// <param name="propertyUpdates">Dictionary of property names and their new values</param>
    /// <returns>A new instance of the value object with the specified properties updated</returns>
    /// <exception cref="ArgumentException">Thrown when a specified property doesn't exist or can't be set</exception>
    /// <remarks>
    /// This method provides a generic way to create modified copies of value objects.
    /// Since value objects are immutable, any "modification" requires creating a new instance.
    /// 
    /// This method uses reflection and should be used sparingly due to performance implications.
    /// It's often better to provide explicit factory methods or constructors for common modifications.
    /// 
    /// Example usage:
    /// <code>
    /// var updatedAddress = address.With(new Dictionary&lt;string, object&gt;
    /// {
    ///     { nameof(Address.Street), "New Street" },
    ///     { nameof(Address.City), "New City" }
    /// });
    /// </code>
    /// </remarks>
    protected virtual ValueObject With(IDictionary<string, object?> propertyUpdates)
    {
        if (propertyUpdates is null || !propertyUpdates.Any())
            return this;

        // Get all constructor parameters
        var constructors = GetType().GetConstructors();
        var constructor = constructors
            .OrderByDescending(c => c.GetParameters().Length)
            .FirstOrDefault();

        if (constructor is null)
        {
            throw new InvalidOperationException($"No suitable constructor found for {GetType().Name}");
        }

        var parameters = constructor.GetParameters();
        var parameterValues = new object?[parameters.Length];

        // Get current property values
        var currentValues = GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead)
            .ToDictionary(p => p.Name, p => p.GetValue(this), StringComparer.OrdinalIgnoreCase);

        // Apply updates
        foreach (var update in propertyUpdates)
        {
            currentValues[update.Key] = update.Value;
        }

        // Match constructor parameters with property values
        for (int i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            var parameterName = parameter.Name!;

            if (currentValues.TryGetValue(parameterName, out var value))
            {
                parameterValues[i] = value;
            }
            else
            {
                // Try to find a property that matches the parameter name (case-insensitive)
                var matchingProperty = currentValues.Keys
                    .FirstOrDefault(k => string.Equals(k, parameterName, StringComparison.OrdinalIgnoreCase));

                if (matchingProperty is not null)
                {
                    parameterValues[i] = currentValues[matchingProperty];
                }
                else if (parameter.HasDefaultValue)
                {
                    parameterValues[i] = parameter.DefaultValue;
                }
                else
                {
                    throw new ArgumentException($"Unable to find value for constructor parameter '{parameterName}'");
                }
            }
        }

        try
        {
            return (ValueObject)constructor.Invoke(parameterValues);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to create new instance of {GetType().Name}", ex);
        }
    }
}
