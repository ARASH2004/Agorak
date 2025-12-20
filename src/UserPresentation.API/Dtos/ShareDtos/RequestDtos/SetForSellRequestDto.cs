using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Dtos.ShareDtos.WriteDtos
{
    public record SetForSellRequestDto(Guid ShareId, decimal SellPrice);
   
}
