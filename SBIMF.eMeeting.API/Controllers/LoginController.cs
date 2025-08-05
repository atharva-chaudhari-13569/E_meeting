using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Login;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.Interface.Login;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly UserAuthComponent _userAuthComponent;

        public LoginController(IUserAuthRepository userAuthRepository)
        {
            _userAuthComponent = new UserAuthComponent(userAuthRepository);
        }

        [AllowAnonymous]
        [HttpPost("UserLogin")]
        public async Task<ActionResult> UserLogin([FromBody] UserAuthRequestDTO userAuthRequestDTO)
        {
            var tuple = await _userAuthComponent.UserLogin(userAuthRequestDTO);
            bool isSuccess = tuple.Item1;
            string message = tuple.Item2;
            UserDetailDTO userDetailDTO = tuple.Item3;

            if (isSuccess)
            {
                var getToken = "dddd";
                //var getToken = TokenBuilder.CreateJsonWebTokenAdmin(adminDetail, _jwtSettings.Audience, _jwtSettings.Issuer, Guid.NewGuid(), DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings.ExpiryMinutes)));

                return Ok(new
                {
                    IsSuccess = isSuccess,
                    Message = message,
                    Token = getToken,
                    UserDetailDTO = userDetailDTO,
                });
            }

            return Ok(new
            {
                IsSuccess = isSuccess,
                Message = message,
                Token = string.Empty,
                UserDetailDTO = userDetailDTO
            });
        }
    }
}
