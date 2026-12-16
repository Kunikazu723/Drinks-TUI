using DrinksInfo.UI.InputOutput;
using DrinksInfo.UI.Workflows;
using Spectre.Console;
using static DrinksInfo.UI.Enums.UserInterfaceEnums;

namespace DrinksInfo.UI;

internal class UserInterface
{

    private readonly BrowseDrinksFlow _browseDrinksWorkflow;
    private readonly FavoriteDrinksFlow _favoriteDrinksFlow;
    private readonly ConsolePrompts _prompts;
    public UserInterface(BrowseDrinksFlow browseDrinksWorkflow, FavoriteDrinksFlow favoriteDrinksFlow, ConsolePrompts prompts)
    {
        _browseDrinksWorkflow = browseDrinksWorkflow;
        _favoriteDrinksFlow = favoriteDrinksFlow;
        _prompts = prompts;
    }

    internal async Task Run()
    {
        while (true)
        {
            Console.Clear();
            var option = _prompts.GetUserEnum<MainMenuOptions>("What do you want to do?", GetLabel);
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
