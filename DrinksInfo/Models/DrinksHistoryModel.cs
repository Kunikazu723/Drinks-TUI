using System;
using System.Collections.Generic;
using System.Text;

namespace DrinksInfo.Models;

internal record class DrinksHistoryModel
{
    public int Id { get; init; }
    public int DrinkApiId { get; init; }
    public string Drinkname { get; init; } = string.Empty;
    public DateTime CreatedAr {  get; init; }
}
