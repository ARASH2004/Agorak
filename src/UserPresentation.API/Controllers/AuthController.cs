using Contract.Dtos.UsersDtos.ReadDtos;
using Contract.Dtos.UsersDtos.WriteDtos;
using Contract.Users;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace UserPresentation.API.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _UserService;
        public AuthController(IUserService UserService)
        {
            this._UserService = _UserService;
        }

        [HttpGet]
        public ActionResult<LoginResponseDto> Login([FromBody] UserLoginRequestDto Dto)
        {
            try
            {
                var LoginWrite = new UserLoginWriteDto(Dto.UserName, ComputeSha256(Dto.Password));
                _UserService.Login(LoginWrite);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult<UserSignInResponseDto> SignIn([FromBody] UserSignInRequestDto Dto)
        {

        }

        [HttpDelete("{UserId}")]
        public ActionResult SignOut(Guid UserId)
        {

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
