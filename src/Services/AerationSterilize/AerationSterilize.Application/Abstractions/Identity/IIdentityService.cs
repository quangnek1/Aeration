using AerationSterilize.Application.Features.V1.Auth.Common;
using AerationSterilize.Domain.Entities.Identity;

namespace AerationSterilize.Application.Abstractions.Identity;
public interface IIdentityService
{
    Task<Response.TokenResponse> LoginAsync(
    string username,
    string password);

    Task<Response.TokenResponse> CreateUserAsync(AppUser appUser, string password);
}
