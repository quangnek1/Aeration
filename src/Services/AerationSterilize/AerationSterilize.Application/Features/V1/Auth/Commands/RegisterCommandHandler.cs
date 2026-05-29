using AerationSterilize.Application.Abstractions.Identity;
using AerationSterilize.Application.Features.V1.Auth.Common;
using AerationSterilize.Domain.Entities.Identity;
using AutoMapper;
using Contracts.Abstractions.Messages;
using Shared.Seedwork;

namespace AerationSterilize.Application.Features.V1.Auth.Commands;
public class RegisterCommandHandler : ICommandHandler<Command.RegisterCommand, Response.TokenResponse>
{
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    public RegisterCommandHandler(IMapper mapper, IIdentityService _identityService)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        this._identityService = _identityService ?? throw new ArgumentNullException(nameof(_identityService));
    }
    public async Task<Result<Response.TokenResponse>> Handle(Command.RegisterCommand request, CancellationToken cancellationToken)
    {
        var appUser = _mapper.Map<AppUser>(request);

        var result = await _identityService.CreateUserAsync(appUser, password: request.Password);

        return Result.Success(result);

    }
}
