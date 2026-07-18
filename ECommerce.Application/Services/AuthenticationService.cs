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

        public AuthenticationService(IIdentityService identityService)
        {
            _identityService = identityService;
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

            var LoginUser = new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = uerResult.data.DisplayName,
                Token = "Token"
            };
            return Result<UserDto>.Ok(LoginUser);
        }
    }
}
