using System.Text.Json.Serialization;

namespace DrinksInfo.ApiDtos;

internal record class Category(
    [property: JsonPropertyName("strCategory")] string Name
    );
