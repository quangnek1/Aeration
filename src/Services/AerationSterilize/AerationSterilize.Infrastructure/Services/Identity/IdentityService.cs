using AerationSterilize.Application.Abstractions.Identity;
using AerationSterilize.Application.Features.V1.Auth.Common;
using AerationSterilize.Domain.Entities.Identity;
using Contracts.Abstractions.Entities;
using Microsoft.AspNetCore.Identity;

namespace AerationSterilize.Infrastructure.Services.Identity;
public class IdentityService : IIdentityService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenServices _tokenServices;
    private readonly IRepositoryBase<UserSession, int> _userSessionRepository;
    public IdentityService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ITokenServices tokenServices,
        IRepositoryBase<UserSession, int> userSessionRepository)
    {
        _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
        _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        _tokenServices = tokenServices ?? throw new ArgumentNullException(nameof(tokenServices));
        _userSessionRepository = userSessionRepository ?? throw new ArgumentNullException(nameof(userSessionRepository));
    }
    public async Task<Response.TokenResponse> CreateUserAsync(AppUser appUser, string password)
    {
        var existedUser = await _userManager.FindByNameAsync(appUser.UserName);

        if (existedUser is not null)
        {
            throw new Exception("Username already exists");
        }

        var result = await _userManager.CreateAsync(appUser, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(x => x.Description));

            throw new Exception(errors);
        }

        var roles = await _userManager.GetRolesAsync(appUser);

        var token = _tokenServices.GetToken(appUser, roles);

        return token;

    }

    public async Task<Response.TokenResponse> LoginAsync(string username, string password)
    {
        var user = await _userManager.FindByNameAsync(username) ?? throw new Exception("Invalid account");

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);

        if (!result.Succeeded)
            throw new Exception("Invalid account");

        var roles = await _userManager.GetRolesAsync(user);

        var token = _tokenServices.GetToken(user, roles);

        var userSession = new UserSession
        {
            UserId = user.Id,
            RefreshToken = token.RefreshToken,
            ExpiredAt = DateTime.UtcNow.AddSeconds(token.ExpiresIn),
        };
        _userSessionRepository.Add(userSession);


        return token;
    }
}
