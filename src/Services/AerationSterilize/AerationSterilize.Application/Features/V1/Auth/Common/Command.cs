using AerationSterilize.Domain.Entities.Identity;
using AutoMapper;
using Contracts.Abstractions.Messages;
using Contracts.Mappings.Interfaces;

namespace AerationSterilize.Application.Features.V1.Auth.Common;
public static class Command
{
    public sealed record LoginCommand(string username, string password) : ICommand<Response.TokenResponse>;
    public sealed record RefreshTokenCommand(string email) : ICommand<Response.TokenResponse>;
    public sealed record RegisterCommand(string Username,
        string Password,
        string Email,
        string FirstName,
        string LastName,
        string FullName
        ) : ICommand<Response.TokenResponse>;




}
