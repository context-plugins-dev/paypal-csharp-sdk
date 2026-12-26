using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models.Enums;

namespace PayPalServerSdk.Models;

/// <summary>
/// The JSON patch object to apply partial updates to resources.
/// </summary>
public record Patch
{
    /// <summary>
    /// The operation.
    /// </summary>
    [JsonPropertyName("op")]
    public required PatchOp Op
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON Pointer to the target document location at which to complete the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// The value to apply. The remove, copy, and move operations do not require a value. Since JSON Patch allows any type for value, the type property is not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    /// <summary>
    /// The JSON Pointer to the target document location from which to move the value. Required for the move operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from")]
    public string? From { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Patch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Op.ValueEquals(other.Op)
            && Path.ValueEquals(other.Path)
            && Value.ValueEquals(other.Value)
            && From.ValueEquals(other.From)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Op);
        hash.AddValue(Path);
        hash.AddValue(Value);
        hash.AddValue(From);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
