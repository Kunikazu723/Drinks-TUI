namespace DrinksInfo.ServiceDtos;

internal record class Drink(
    int Id,
    string Name,
    string Category,
    string IBA,
    string Alcohol,
    string Instructions,
    List<(string Ingredient, string Measure)> Ingredients,
    string ImageUrl
    );
