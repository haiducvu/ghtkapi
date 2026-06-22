using Microsoft.Extensions.Configuration;

namespace ClientAuthentication;

public class ClientAuthenticationFactory
{
    public static IClientSourceAuthenticationHandler CreateClientSourceAuthenticationHandler(IConfiguration configuration)
    {
        var t = configuration["AuthenticationService"];
        if (t == "Remote")
        {
            return new RemoteClientSourceAuthenticationHandler(
                configuration.GetConnectionString("RemoteAuthenticationService")
                ?? throw new Exception("Missing RemoteAuthenticationService connection string"));
        }

        throw new Exception("Invalid authentication service type");
    }
}
