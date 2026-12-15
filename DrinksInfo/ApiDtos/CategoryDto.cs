using System.Text.Json.Serialization;

namespace DrinksInfo.ApiDtos;

internal record class CategoryDto(
    [property: JsonPropertyName("strCategory")] string Name
    );
