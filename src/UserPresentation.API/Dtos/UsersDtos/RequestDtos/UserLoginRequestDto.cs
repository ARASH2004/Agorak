using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Dtos.UsersDtos.WriteDtos
{
    public record UserLoginRequestDto(string UserName, string Password);
  
}
