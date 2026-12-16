using DrinksInfo.UI.Enums;
using DrinksInfo.UI.Workflows;
using Spectre.Console;
using static DrinksInfo.UI.Enums.UserInterfaceEnums;

namespace DrinksInfo.UI;

internal class UserInterface
{

    private readonly BrowseDrinksFlow _browseDrinksWorkflow;
    private readonly FavoriteDrinksFlow _favoriteDrinksFlow;

    public UserInterface(BrowseDrinksFlow browseDrinksWorkflow, FavoriteDrinksFlow favoriteDrinksFlow)
    {
        _browseDrinksWorkflow = browseDrinksWorkflow;
        _favoriteDrinksFlow = favoriteDrinksFlow;
    }

    private MainMenuOptions GetUserOption()
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<MainMenuOptions>()
            .Title("What do you want to do?")
            .AddChoices(Enum.GetValues<MainMenuOptions>())
            .UseConverter(UserInterfaceEnums.GetLabel));
    }

    internal async Task Run()
    {
        while (true)
        {
            Console.Clear();
            var option = GetUserOption();
            switch (option)
            {
                case MainMenuOptions.FavoriteDrinks:
                    await _favoriteDrinksFlow.FavoriteDrinksAsync();
                    break;
                case MainMenuOptions.LookUpDrink:
                    await _browseDrinksWorkflow.BrowseDrinks();
                    break;
                case MainMenuOptions.PopularDrinks:
                    break;
                case MainMenuOptions.PreviouslyViewedDrinks:
                    break;
                case MainMenuOptions.Exit:
                    return;
                default:
                    break;
            }
        }

    }
}
