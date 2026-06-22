namespace ClientAuthentication;

public class RemoteClientSourceAuthenticationHandler(string authenticationServiceUrl) : IClientSourceAuthenticationHandler
{
    public Task<bool> ValidateAsync(string clientSource) => Task.FromResult(!string.IsNullOrEmpty(clientSource));
}
