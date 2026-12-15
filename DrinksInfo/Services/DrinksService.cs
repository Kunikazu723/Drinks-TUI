using DrinksInfo.ApiDtos;
using DrinksInfo.ServiceDtos;
using System.Net.Http.Json;

namespace DrinksInfo.Services;

internal class DrinksService
{
    private readonly HttpClient _httpClient;

    internal DrinksService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    internal async Task<List<string>?> GetCategoriesNamesAsync()
    {
        var drinksResponse = await _httpClient.GetFromJsonAsync<DrinksReponse<Category>>("https://www.thecocktaildb.com/api/json/v1/1/list.php?c=list");
        if (drinksResponse is null)
        {
            return null;
        }

        return drinksResponse.Objects
            .Select(category => category.Name)
            .ToList();
    }

    internal async Task<List<DrinkSummary>?> GetDrinksSummariesByCategoryAsync(string categoryName)
    {
        var drinksResponse = await _httpClient.GetFromJsonAsync<DrinksReponse<DrinkSummary>>($"https://www.thecocktaildb.com/api/json/v1/1/filter.php?c={Uri.EscapeDataString(categoryName)}");
        if (drinksResponse is null)
            return null;

        return drinksResponse.Objects;
    }

    internal async Task<Drink?> GetDrinkDetailsByIdAsync(int drinkId)
    {
        var drinksResponse = await _httpClient.GetFromJsonAsync<DrinksReponse<Dictionary<string, string>>>($"https://www.thecocktaildb.com/api/json/v1/1/lookup.php?i={drinkId}");
        if (drinksResponse is null)
            return null;
        var plainDrink = drinksResponse.Objects[0];
        var mappedDrink = new Drink(
            Id: drinkId,
            Name: plainDrink["strDrink"],
            Category: plainDrink["strCategory"],
            IBA: plainDrink["strIBA"],
            Alcohol: plainDrink["strAlcoholic"],
            Instructions: plainDrink["strInstructions"],
            ImageUrl: null,
            Ingredients: new List<(string, string)>()
            );
        for (int i = 1; i <= 15; i++)
        {
            var ingredient = plainDrink[$"strIngredient{i}"];
            var measure = plainDrink[$"strMeasure{i}"];
            if (string.IsNullOrEmpty(ingredient) && string.IsNullOrEmpty(measure))
            {
                continue;
            }
            mappedDrink.Ingredients.Add(
                (ingredient ?? "N/A", measure ?? "N/A")
                );
        }


        return mappedDrink;
    }
}
