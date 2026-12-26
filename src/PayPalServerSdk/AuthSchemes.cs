using PayPalServerSdk.Core;
using PayPalServerSdk.Core.Authentication;
using PayPalServerSdk.Core.Authentication.OAuth2;
using PayPalServerSdk.Core.Authentication.OAuth2.ClientCredentials;

namespace PayPalServerSdk;

internal sealed class AuthSchemes
{
    public IAuthScheme Oauth2 { get; }

    public AuthSchemes(PayPalServerSdkClientOptions options, Server server, RawClient rawClient)
    {
        Oauth2 =
            OAuth2Scheme<OAuth2ClientCredentials>.Create(
                "Oauth2",
                options.Oauth2.WithEnvironmentDefaults(
                    "PAY_PAL_SERVER_SDK_OAUTH2_CLIENT_ID",
                    "PAY_PAL_SERVER_SDK_OAUTH2_CLIENT_SECRET",
                    "PAY_PAL_SERVER_SDK_OAUTH2_SCOPE"),
                OAuth2ClientCredentialsStrategy.ForBasicAuthRequest(server.Default("/v1/oauth2/token"), rawClient),
                options.TimeProvider);
    }
}
