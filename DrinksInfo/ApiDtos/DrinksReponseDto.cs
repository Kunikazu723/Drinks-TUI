using System.Text.Json.Serialization;

namespace DrinksInfo.ApiDtos;

internal record class DrinksReponseDto<T>(
    [property: JsonPropertyName("drinks")] List<T> Objects
    );
