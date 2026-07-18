using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService , ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }
        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var uerResult =await _identityService.FindByEmailAsync(loginDto.Email);
            if(!uerResult.IsSuccess)
                return Result<UserDto>.Fail(uerResult.Errors);

            var passwordResult = await _identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if(!passwordResult.IsSuccess)
                return Result<UserDto>.Fail(passwordResult.Errors);
            if(!passwordResult.data)
                return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email or Password"));

            var user = uerResult.data;
            var roleResult = await _identityService.GetUserRoles(user.Email);
            var roles = roleResult.data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);
            var LoginUser = new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = user.DisplayName,
                Token = token
            };
            return Result<UserDto>.Ok(LoginUser);
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateUserAsync(registerDto , ct);
            if (!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }

            var user = userResult.data;
            var roleResult = await _identityService.GetUserRoles(user.Email);
            var roles = roleResult.data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = token
            });
        }
    }
}
