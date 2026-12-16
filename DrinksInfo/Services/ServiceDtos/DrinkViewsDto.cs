using System;
using System.Collections.Generic;
using System.Text;

namespace DrinksInfo.Services.ServiceDtos;

internal class DrinkViewsDto
{
    internal long DrinkApiId { get; set; }
    internal string DrinkName { get; set; } = string.Empty;
    internal int Views { get; set; }
}
