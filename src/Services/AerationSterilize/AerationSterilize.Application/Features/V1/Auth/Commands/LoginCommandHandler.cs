using System.Security.Principal;
using AerationSterilize.Application.Abstractions.Identity;
using AerationSterilize.Application.Features.V1.Auth.Common;
using AutoMapper;
using Contracts.Abstractions.Messages;
using Shared.Seedwork;

namespace AerationSterilize.Application.Features.V1.Auth.Commands;
public class LoginCommandHandler : ICommandHandler<Command.LoginCommand, Response.TokenResponse>
{
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    public LoginCommandHandler(IMapper mapper, IIdentityService _identityService)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        this._identityService = _identityService ?? throw new ArgumentNullException(nameof(_identityService));
    }
    public async Task<Result<Response.TokenResponse>> Handle(Command.LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.LoginAsync(request.username, request.password);

        return Result.Success(result);
    }
}
