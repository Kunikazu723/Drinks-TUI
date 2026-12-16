using DrinksInfo.Daos;
using DrinksInfo.Daos.Models;
using DrinksInfo.Services;
using DrinksInfo.UI.InputOutput;

namespace DrinksInfo.UI.Workflows;

internal class FavoriteDrinksFlow
{
    private readonly ConsolePrompts _prompts;
    private readonly ConsoleDisplay _display;
    private readonly FavoriteDrinksDao _favoriteDrinksDao;
    private readonly DrinksApiService _drinksService;

    public FavoriteDrinksFlow(ConsoleDisplay display, ConsolePrompts prompts, FavoriteDrinksDao favoriteDrinksDao, DrinksApiService drinksService)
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
            _display.Message("Favorite drinks list is empty", Styles.Error);
            _prompts.Intermission();
            return;
        }

        FavoriteDrinksModel? choice = _prompts.PromptForItem(favoriteDrinks, "Select favorite drink", (drink) => drink.Name);
        if (choice is null)
        {
            _display.Message("Error: Could not display choice prompt", Styles.Error);
            return;
        }

        var drinkDetails = await _drinksService.GetDrinkDetailsByIdAsync(choice.ApiId);
        if (drinkDetails is null)
        {
            _display.Message($"Sorry, details about drink {choice.Name} could not be found", Styles.Error);
            return;
        }
        _display.DisplayDrinkDetails(drinkDetails);
        var removeFromFavorites = _prompts.ConfirmationPrompt("Remove from favorites?");
        if (removeFromFavorites)
        {
            
            if (_favoriteDrinksDao.DeleteItemById(choice.Id))
            {
                _display.Message($"Successfully removed {choice.Name} from Favorites list", Styles.Success);
            }
        }
        _prompts.Intermission();
    }
}
