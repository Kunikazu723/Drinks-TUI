using DrinksInfo.ApiDtos;
using DrinksInfo.ServiceDtos;
using DrinksInfo.Services;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class BrowseDrinksFlow
{
    private readonly DrinksService _drinksService;
    private readonly FavoriteDrinksService _favoriteDrinksService;
    private readonly ConsolePrompts _prompts;
    private readonly ConsoleDisplay _display;
    public BrowseDrinksFlow(DrinksService drinksService, ConsolePrompts prompts, ConsoleDisplay display, FavoriteDrinksService favoriteDrinksService)
    {
        _drinksService = drinksService;
        _prompts = prompts;
        _display = display;
        _favoriteDrinksService = favoriteDrinksService;
    }

    internal async Task BrowseDrinks()
    {
        Console.Clear();
        var categoryNames = await _drinksService.GetCategoriesNamesAsync();
        var categoryChoice = _prompts.PromptForCategory(categoryNames);
        if (categoryChoice is null)
        {
            _display.Message("No categories available", _display.ErrorStyle);
            return;
        }
        if (categoryChoice == _prompts.ExitOption)
            return;

        var drinksSummaries = await _drinksService.GetDrinksSummariesByCategoryAsync(categoryChoice);
        if (drinksSummaries.Count == 0)
        {
            _display.Message("Drinks names are not available", _display.ErrorStyle);
            return;
        }

        DrinkSummaryDto chosenDrink = _prompts.PromptForDrink(drinksSummaries);

        DrinkDetailsDto? drinkDetails = await _drinksService.GetDrinkDetailsByIdAsync(chosenDrink.Id);
        if (drinkDetails is null)
        {
            _display.Message($"Drink details for {chosenDrink.Name} is not available", _display.ErrorStyle);
            _prompts.Intermission();
            return;
        }

        _display.DisplayDrinkDetails(drinkDetails);
        var addToFavorites = _prompts.ConfirmationPrompt("Add Drink to favorites?", _display.PromptStyle);
        if (addToFavorites)
        {
            var result = _favoriteDrinksService.AddDrinkToFavorites(chosenDrink);
            switch (result)
            {
                case FavoriteDrinksService.AddToFavoritesResult.Success:
                    _display.Message($"Drink {chosenDrink.Name} successfully added to Favorites list", _display.SuccessStyle);
                    break;
                case FavoriteDrinksService.AddToFavoritesResult.Failure:
                    _display.Message($"Failed to add drink to Favorites list", _display.ErrorStyle);
                    break;
                case FavoriteDrinksService.AddToFavoritesResult.AlreadyFavorited:
                    _display.Message($"{chosenDrink.Name} is already in Favorites List", _display.ErrorStyle);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        _prompts.Intermission();
    }

}
