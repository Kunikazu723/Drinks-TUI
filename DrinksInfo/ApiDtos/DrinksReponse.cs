using System.Text.Json.Serialization;

namespace DrinksInfo.ApiDtos;

internal record class DrinksReponse<T>(
    [property: JsonPropertyName("drinks")] List<T> Objects
    );
