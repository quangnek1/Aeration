using AerationSterilize.Domain.Entities.Identity;
using AerationSterilize.Application.Features.V1.Auth.Common;

namespace AerationSterilize.Application.Abstractions.Identity;
public interface ITokenServices
{
    Response.TokenResponse GetToken(AppUser user, IList<string> roles);
}
