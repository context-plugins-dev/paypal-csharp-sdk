namespace PayPalServerSdk.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// PayPal Sandbox Environment
    /// </summary>
    Sandbox,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Sandbox;
    }
}
