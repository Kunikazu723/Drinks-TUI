using System.Text.Json.Serialization;

namespace DrinksInfo.ApiDtos;

internal record class DrinkSummary(
    [property: JsonPropertyName("idDrink")] int Id,
    [property: JsonPropertyName("strDrink")] string Name,
    [property: JsonPropertyName("strDrinkThumb")] Uri DrinkPictureUrl
    )
{
}
