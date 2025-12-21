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
            _UserService = UserService;
            _JWTService = JWTService;
        }

        [HttpGet]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] UserLoginRequestDto request)
        {
            try
            {
                var LoginWrite = new UserLoginWriteDto(request.UserName, ComputeSha256(request.Password));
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
        public async Task<ActionResult<UserSignInResponseDto>> SignIn([FromBody] UserSignInRequestDto request)
        {
            try
            {
                if (_UserService == null)
                    throw new Exception("_UserService is null in controller");
                var UserWrite = new UserWriteDto(request.WalletId, request.UserName, ComputeSha256(request.Password), request.FullName, request.Age, request.Role);
                await _UserService.RegisterUser(UserWrite);
                return Ok($"Wellcome {request.UserName}");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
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
