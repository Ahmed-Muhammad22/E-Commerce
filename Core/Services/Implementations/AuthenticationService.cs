using Domain.Entities.IdentityModule;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Services.Abstraction.Contracts;
using Shared.Dtos.IdentityModule;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services.Implementations
{
    internal class AuthenticationService(UserManager<User> _userManager) : IAuthenticationService
    {
        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
           //Email already exist [exist ==> acc]
           var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) throw new UnauthorizedException();
            //check password
            var result = await _userManager.CheckPasswordAsync(user,loginDto.Password);
            if (!result) throw new UnauthorizedException();
            return new UserResultDto(user.DisplayName, await CreateTokenAsync(user), user.Email);

        }

        public async Task<UserResultDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                PhoneNumber = registerDto.PhoneNumber,
            };
          var result =  await _userManager.CreateAsync(user, registerDto.Password);
            //Validate
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ValidationException(errors);
            }
            return new UserResultDto(user.DisplayName,await CreateTokenAsync(user), user.Email);
        }

        //Token ==> Encrypted string ==> function return string
        //Helper Method
        private async Task<string> CreateTokenAsync (User user)
        {
            //Claims
            //Name , email , roles [m-m]
            var claims = new List<Claim>
            {
                new Claim (ClaimTypes.Name, user.DisplayName),
                new Claim (ClaimTypes.Email, user.Email),
            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            //Secret key ==> SymmetricSecurityKey
            //484bd5750fba4b2517bc99c7f7142e565b2c547cec12060545d5f02326842e2e
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("484bd5750fba4b2517bc99c7f7142e565b2c547cec12060545d5f02326842e2e"));
            //Algorithm [algorithm + key]
            var signInCreds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer: "https://localhost:7232",audience:"AngularProject",claims:claims,expires:DateTime.UtcNow.AddDays(30),signingCredentials:signInCreds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
