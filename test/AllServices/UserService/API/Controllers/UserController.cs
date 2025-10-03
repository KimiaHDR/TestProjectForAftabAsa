using test.AllServices.CommonServices.Application.Contracts.Dtos;
using test.AllServices.UserService.Application.Contracts.Dtos;
using test.AllServices.UserService.Infrastructure.Data.Config;
using test.AllServices.UserService.Application.Contracts.Validator;
using Microsoft.AspNetCore.Mvc;
using test.AllServices.UserService.Application.Services;

namespace test.AllServices.UserService.API.Controllers
{
    [Route("[controller]/[action]")]
    [Produces("application/json")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserServiceVersionTwo _userServiceVersionTwo;
        private readonly TokenGeneration _tokenGeneration;
        public UserController(UserServiceVersionTwo userServiceVersionTwo, TokenGeneration tokenGeneration)
        {
            _userServiceVersionTwo = userServiceVersionTwo;
            _tokenGeneration = tokenGeneration;
        }



        [HttpPost]
        public async Task<IActionResult> LoginWhithPhone(LoginWithPhoneDto loginWithPhoneDto)
        {
            return Ok(await _userServiceVersionTwo.LoginWhitPhone(loginWithPhoneDto, Response));

        }

        //======================
        [MyAuthorize(new[] { TokenType.VerifyPhone })]
        [HttpPost]
        public async Task<IActionResult> VerifyPhone(VerifyPhoneDto verifyPhoneDto)
        {
            return Ok(await _userServiceVersionTwo.VerifyPhone(verifyPhoneDto, Response, HttpContext));
        }

        //======================
        [MyAuthorize(new[] { TokenType.SetPass })]

        [HttpPost]
        public async Task<IActionResult> SetPass(SetPasswordDto setPassDto)
        {
            return Ok(await _userServiceVersionTwo.SetPass(setPassDto, HttpContext, Response));
        }

        //======================
        [MyAuthorize(new[] { TokenType.EnterPass })]

        [HttpPost]
        public async Task<IActionResult> EnterPass(EnterPassDto enterPassDto)
        {
            return Ok(await _userServiceVersionTwo.EnterPass(enterPassDto, HttpContext, Response));
        }
        //======================

        [MyAuthorize(new[] { TokenType.RefreshToken })]
        [HttpPost]
        public async Task NewRefreshToken()
        {
            await _tokenGeneration.CreateNewRefreshToken(Request, HttpContext);
        }

        //======================

        [HttpGet]
        public async Task<string> GetVerifyCode(string code)
        {
            return await _userServiceVersionTwo.GetVerifyPhoneCode(code);
        }

        //======================
        [MyAuthorize(new[] { TokenType.AccessToken })]
        [HttpPost]
        public async Task<IActionResult> GetProfile(PanelIdentityDto<object> panelIdentityDto)
        {
            return Ok(await _userServiceVersionTwo.GetProfile(Request, HttpContext, panelIdentityDto.RoleId));
        }
    }
}
