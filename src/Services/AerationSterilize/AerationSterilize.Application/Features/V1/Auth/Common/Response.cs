namespace AerationSterilize.Application.Features.V1.Auth.Common;
public sealed class Response
{
    public record TokenResponse(string AccessToken,string RefreshToken, int ExpiresIn);
}
