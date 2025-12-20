using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Dtos.WaletDtos.WriteDtos
{
    public record AddWalletRequestDto(Guid UserId, decimal Balance);
    
}
