using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Extensions;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Models;

/// <summary>
/// The error details. Required for client-side <c>4XX</c> errors.
/// </summary>
public record ErrorDetails
{
    /// <summary>
    /// The field that caused the error. If this field is in the body, set this value to the field's JSON pointer value. Required for client-side errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field")]
    public string? Field { get; init; }

    /// <summary>
    /// The value of the field that caused the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>
    /// The location of the field that caused the error. Value is <c>body</c>, <c>path</c>, or <c>query</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; } = "body";

    /// <summary>
    /// The unique, fine-grained application-level error code.
    /// </summary>
    [JsonPropertyName("issue")]
    public required string Issue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of request-related <see href="/api/rest/responses/#hateoas-links">HATEOAS links</see> that are either relevant to the issue by providing additional information or offering potential resolutions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    [MinLength(1)]
    [MaxLength(4)]
    public IReadOnlyList<LinkDescription>? Links { get; init; }

    /// <summary>
    /// The human-readable description for an issue. The description can change over the lifetime of an API, so clients must not depend on this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ErrorDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Field.ValueEquals(other.Field)
            && Value.ValueEquals(other.Value)
            && Location.ValueEquals(other.Location)
            && Issue.ValueEquals(other.Issue)
            && Links.ValueEquals(other.Links)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Field);
        hash.AddValue(Value);
        hash.AddValue(Location);
        hash.AddValue(Issue);
        hash.AddValue(Links);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
