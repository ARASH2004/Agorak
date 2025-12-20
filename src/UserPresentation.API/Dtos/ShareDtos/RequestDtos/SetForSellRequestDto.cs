using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserPresentation.API.Dtos.ShareDtos.RequestDtos
{
    public record SetForSellRequestDto(Guid ShareId, decimal SellPrice);
   
}
