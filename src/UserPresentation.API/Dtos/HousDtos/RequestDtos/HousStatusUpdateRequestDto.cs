using Domain.Houses.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract.Dtos.HousDtos.WriteDtos;

public record HousStatusUpdateRequestDto(Guid HousId,HousStatus housStatus);

