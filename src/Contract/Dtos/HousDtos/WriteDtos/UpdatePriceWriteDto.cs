using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Dtos.HousDtos.WriteDtos
{
    public record UpdatePriceWriteDto(Guid HousId,decimal Price);
    
}
