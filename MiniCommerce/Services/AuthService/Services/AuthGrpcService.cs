using AuthService.Models;
using Grpc.Core;
using Microsoft.AspNetCore.Identity;
using MiniCommerce.Contracts.Protos;

namespace AuthService.Services;

public class AuthGrpcService : MiniCommerce.Contracts.Protos.AuthService.AuthServiceBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthGrpcService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public override async Task<CheckUserResponse> CheckUser(CheckUserRequest request, ServerCallContext context)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        return new CheckUserResponse
        {
            Exists = user != null,
            Email = user?.Email ?? string.Empty
        };
    }
}
