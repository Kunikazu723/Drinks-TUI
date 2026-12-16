using System;
using System.Collections.Generic;
using System.Text;

namespace DrinksInfo.Services.ServiceDtos;

internal class DrinksHistoryDto
{
    public string Drinkname { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
