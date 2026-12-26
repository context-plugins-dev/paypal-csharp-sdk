using System;
using PayPalServerSdk.Core.Models;

namespace PayPalServerSdk.Servers;

public class DefaultOptions
{
    public SandboxOptions Sandbox { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Sandbox => new UrlTemplate(Sandbox.BaseUrl, path, []),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class SandboxOptions
    {
        public string BaseUrl { get; set; } = "https://api-m.sandbox.paypal.com";
    }
}
