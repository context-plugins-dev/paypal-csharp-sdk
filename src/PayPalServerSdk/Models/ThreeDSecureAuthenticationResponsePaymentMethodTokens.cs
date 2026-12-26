using System.Text.Json.Serialization;
using PayPalServerSdk.Core.Models;
using PayPalServerSdk.Models.Enums;

namespace PayPalServerSdk.Models;

/// <summary>
/// Results of 3D Secure Authentication.
/// </summary>
public record ThreeDSecureAuthenticationResponsePaymentMethodTokens
{
    /// <summary>
    /// Transactions status result identifier. The outcome of the issuer's authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authentication_status")]
    public PaResStatus? AuthenticationStatus { get; init; }

    /// <summary>
    /// Status of Authentication eligibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enrollment_status")]
    public AuthenticationEligibilityStatus? EnrollmentStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
