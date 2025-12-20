using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserPresentation.API.Dtos.UsersDtos.RequestDtos
{
    public record UserLoginRequestDto(string UserName, string Password);
  
}
