using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserPresentation.API.Dtos.HousDtos.RequestDtos
{
    public record UpdateHousPriceRequestDto(Guid HousId,decimal Price);
    
}
