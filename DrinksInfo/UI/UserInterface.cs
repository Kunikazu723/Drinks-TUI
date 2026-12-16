using DrinksInfo.UI.InputOutput;
using DrinksInfo.UI.Workflows;
using Spectre.Console;
using static DrinksInfo.UI.Enums.UserInterfaceEnums;

namespace DrinksInfo.UI;

internal class UserInterface
{

    private readonly BrowseDrinksFlow _browseDrinksWorkflow;
    private readonly FavoriteDrinksFlow _favoriteDrinksFlow;
    private readonly PreviousDrinksFlow _previousDrinksFlow;
    private readonly TopDrinksFlow _topDrinksFlow;
    private readonly ConsolePrompts _prompts;
    public UserInterface(BrowseDrinksFlow browseDrinksWorkflow, FavoriteDrinksFlow favoriteDrinksFlow, ConsolePrompts prompts, PreviousDrinksFlow previousDrinksFlow, TopDrinksFlow topDrinksFlow)
    {
        _browseDrinksWorkflow = browseDrinksWorkflow;
        _favoriteDrinksFlow = favoriteDrinksFlow;
        _prompts = prompts;
        _previousDrinksFlow = previousDrinksFlow;
        _topDrinksFlow = topDrinksFlow;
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
                    await _topDrinksFlow.Run();
                    break;
                case MainMenuOptions.PreviouslyViewedDrinks:
                    _previousDrinksFlow.DrinksHistory();
                    break;
                case MainMenuOptions.Exit:
                    return;
                default:
                    break;
            }
            _prompts.Intermission();
        }

    }
}
