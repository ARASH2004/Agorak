using Contract.Dtos.UsersDtos.WriteDtos;
using Contract.Users;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UserPresentation.API.Dtos.UsersDtos.RequestDtos;
using UserPresentation.API.Dtos.UsersDtos.ResponseDtos;
using UserPresentation.API.Services;

namespace UserPresentation.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _UserService;
        private readonly JWTService _JWTService;

        public AuthController(IUserService UserService,JWTService JWTService)
        {
            this._UserService = _UserService;
            _JWTService = JWTService;
        }

        [HttpGet]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] UserLoginRequestDto Dto)
        {
            try
            {
                var LoginWrite = new UserLoginWriteDto(Dto.UserName, ComputeSha256(Dto.Password));
                var User =await _UserService.Login(LoginWrite);
                var Token = _JWTService.GenerateToken(User);
                return Ok(new LoginResponseDto(Token));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserSignInResponseDto>> SignIn([FromBody] UserSignInRequestDto Dto)
        {
            var UserWrite = new UserWriteDto(Dto.WalletId, Dto.UserName, ComputeSha256(Dto.Password), Dto.FullName, Dto.Age, Dto.Role);
            await _UserService.RegisterUser(UserWrite);
            return Ok($"Wellcome {Dto.UserName}");
        }

        [HttpDelete("{UserId}")]
        public async Task<ActionResult> SignOut(Guid UserId)
        {
            try
            {
                await _UserService.SingOut(UserId);
                return Ok("You Signed Out");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [NonAction]
        private string ComputeSha256(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            // Convert to hex string
            var sb = new StringBuilder();
            foreach (var b in hash)
                sb.Append(b.ToString("x2"));
            return sb.ToString();                                                                                                                     }
        }
}
