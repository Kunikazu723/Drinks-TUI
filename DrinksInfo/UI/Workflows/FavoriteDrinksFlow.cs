using DrinksInfo.Daos;
using DrinksInfo.Models;
using DrinksInfo.Services;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class FavoriteDrinksFlow
{
    private readonly ConsolePrompts _prompts;
    private readonly ConsoleDisplay _display;
    private readonly FavoriteDrinksDao _favoriteDrinksDao;
    private readonly DrinksService _drinksService;

    public FavoriteDrinksFlow(ConsoleDisplay display, ConsolePrompts prompts, FavoriteDrinksDao favoriteDrinksDao, DrinksService drinksService)
    {
        _display = display;
        _prompts = prompts;
        _favoriteDrinksDao = favoriteDrinksDao;
        _drinksService = drinksService;
    }

    internal async Task FavoriteDrinksAsync()
    {
        List<FavoriteDrinksModel> favoriteDrinks = _favoriteDrinksDao.GetAllItems();
        if (favoriteDrinks.Count == 0)
        {
            _display.Message("Favorite drinks list is empty", _display.ErrorStyle);
            _prompts.Intermission();
            return;
        }

        FavoriteDrinksModel choice = _prompts.PromptForFavoriteDrink(favoriteDrinks);

        var drinkDetails = await _drinksService.GetDrinkDetailsByIdAsync(choice.ApiId);
        if (drinkDetails is null)
        {
            _display.Message($"Sorry, details about drink {choice.Name} could not be found", _display.ErrorStyle);
            return;
        }
        _display.DisplayDrinkDetails(drinkDetails);
        var removeFromFavorites = _prompts.ConfirmationPrompt("Remove from favorites?", _display.PromptStyle);
        if (removeFromFavorites)
        {
            int rowsAffected = _favoriteDrinksDao.DeleteItemById(choice.Id);
            if (rowsAffected > 0)
            {
                _display.Message($"Successfully removed {choice.Name} from Favorites list", _display.SuccessStyle);
            }
        }
        _prompts.Intermission();
    }
}
